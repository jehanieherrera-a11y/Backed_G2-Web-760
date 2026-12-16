using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.LogEntries;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;
using EntryStatus = SIGEPP_G2.Constants.AppConstants.LogEntryStatus;

namespace SIGEPP_G2.Services;

public class LogEntryService(
    FirebaseService firebase,
    IFirestoreRepository<LogEntry> logEntries,
    IFirestoreRepository<Internship> internships,
    IFirestoreRepository<Company> companies,
    INotificationService notifications) : ILogEntryService
{
    private const double MaxHoursPerDay = 12;
    private static readonly string[] ValidStatuses =
        { EntryStatus.Pending, EntryStatus.Validated, EntryStatus.Rejected };

    private static double R(double value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    
    public async Task<LogEntryDto> CreateAsync(string studentId, CreateLogEntryRequest request)
        {
            var date = ToUtcDate(request.Date);
            var hours = R(request.Hours);
    
            var created = await firebase.Db.RunTransactionAsync(async tx =>
            {
                var internshipRef = internships.DocumentRef(request.InternshipId);
                var internshipSnap = await tx.GetSnapshotAsync(internshipRef);
                if (!internshipSnap.Exists) throw AppException.NotFound("La práctica no existe.");
    
                var internship = internshipSnap.ConvertTo<Internship>();
                if (internship.StudentId != studentId) throw AppException.NotFound("La práctica no existe.");
                EnsureInProgress(internship);
    
                var entriesSnap = await tx.GetSnapshotAsync(
                    logEntries.Collection.WhereEqualTo("InternshipId", request.InternshipId));
                var entries = entriesSnap.Documents.Select(d => d.ConvertTo<LogEntry>()).ToList();
    
                EnsureDailyLimit(entries, date, hours, exceptId: null);
    
                internship.RegisteredHours = R(internship.RegisteredHours + hours);
                internship.PendingHours = R(internship.PendingHours + hours);
                EnsureNotOverRequired(internship);

                var entryRef = logEntries.Collection.Document();
                var entry = new LogEntry
                {
                    Id = entryRef.Id,
                    InternshipId = internship.Id,
                    StudentId = studentId,
                    CompanyId = internship.CompanyId,
                    Date = date,
                    Hours = hours,
                    Description = request.Description.Trim(),
                    Status = EntryStatus.Pending
                };
                
                tx.Create(entryRef, entry);
                tx.Update(internshipRef, CounterUpdate(internship));
                return entry;
            });

            return LogEntryDto.From(created);
        }
    public async Task<LogEntryDto> UpdateAsync(string studentId, string id, SaveLogEntryRequest request)
    {
        var date = ToUtcDate(request.Date);
        var hours = R(request.Hours);

        var updated = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var entryRef = logEntries.DocumentRef(id);
            var entrySnap = await tx.GetSnapshotAsync(entryRef);
            if (!entrySnap.Exists) throw AppException.NotFound("El registro no existe.");

            var entry = entrySnap.ConvertTo<LogEntry>();
            if (entry.StudentId != studentId) throw AppException.NotFound("El registro no existe.");
            EnsureNotLocked(entry);

            var internshipRef = internships.DocumentRef(entry.InternshipId);
            var internship = (await tx.GetSnapshotAsync(internshipRef)).ConvertTo<Internship>();
            EnsureInProgress(internship);

            var entriesSnap = await tx.GetSnapshotAsync(
                logEntries.Collection.WhereEqualTo("InternshipId", entry.InternshipId));
            var entries = entriesSnap.Documents.Select(d => d.ConvertTo<LogEntry>()).ToList();

            EnsureDailyLimit(entries, date, hours, exceptId: id);
            
            var previouslyCounted = entry.Status == EntryStatus.Pending ? entry.Hours : 0;
            var delta = hours - previouslyCounted;

            internship.RegisteredHours = R(Math.Max(0, internship.RegisteredHours + delta));
            internship.PendingHours = R(Math.Max(0, internship.PendingHours + delta));
            EnsureNotOverRequired(internship);

            entry.Date = date;
            entry.Hours = hours;
            entry.Description = request.Description.Trim();
            entry.Status = EntryStatus.Pending;
            entry.ReviewComment = null;
            entry.ReviewedBy = null;
            entry.ReviewedAt = null;
            entry.UpdatedAt = DateTime.UtcNow;

            tx.Set(entryRef, entry);
            tx.Update(internshipRef, CounterUpdate(internship));
            return entry;
        });

        return LogEntryDto.From(updated);
    }

    public async Task DeleteAsync(string studentId, string id)
    {
        await firebase.Db.RunTransactionAsync<object?>(async tx =>
        {
            var entryRef = logEntries.DocumentRef(id);
            var entrySnap = await tx.GetSnapshotAsync(entryRef);
            if (!entrySnap.Exists) throw AppException.NotFound("El registro no existe.");

            var entry = entrySnap.ConvertTo<LogEntry>();
            if (entry.StudentId != studentId) throw AppException.NotFound("El registro no existe.");
            EnsureNotLocked(entry);

            var internshipRef = internships.DocumentRef(entry.InternshipId);
            var internship = (await tx.GetSnapshotAsync(internshipRef)).ConvertTo<Internship>();
            EnsureInProgress(internship);

            if (entry.Status == EntryStatus.Pending)
            {
                internship.RegisteredHours = R(Math.Max(0, internship.RegisteredHours - entry.Hours));
                internship.PendingHours = R(Math.Max(0, internship.PendingHours - entry.Hours));
                tx.Update(internshipRef, CounterUpdate(internship));
            }

            tx.Delete(entryRef);
            return null;
        });
    }
    
    public async Task<List<LogEntryDto>> GetByInternshipAsync(
        string internshipId, string userId, string role, string? companyId, string? status)
    {
        if (!string.IsNullOrWhiteSpace(status) && !ValidStatuses.Contains(status))
            throw AppException.BadRequest($"Estado inválido. Valores permitidos: {string.Join(", ", ValidStatuses)}.");

        var internship = await internships.GetByIdAsync(internshipId)
                         ?? throw AppException.NotFound("La práctica no existe.");

        var allowed = role switch
        {
            AppConstants.Roles.Admin => true,
            AppConstants.Roles.Student => internship.StudentId == userId,
            AppConstants.Roles.Company => internship.CompanyId == companyId,
            _ => false
        };
        if (!allowed) throw AppException.NotFound("La práctica no existe.");

        var list = await logEntries.QueryAsync(c => c.WhereEqualTo("InternshipId", internshipId));

        return list
            .Where(e => string.IsNullOrWhiteSpace(status) || e.Status == status)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.CreatedAt)
            .Select(LogEntryDto.From)
            .ToList();
    }
    
    public async Task<LogEntryDto> ReviewAsync(string companyId, string userId, string id, ReviewLogEntryRequest request)
    {
        if (!request.Approve && string.IsNullOrWhiteSpace(request.comment))
            throw AppException.BadRequest("Debes indicar un comentario al rechazar las horas.", "comment_required");

        var company = await companies.GetByIdAsync(companyId)
                      ?? throw AppException.Forbidden("Tu empresa no existe.", "company_not_found");

        if (company.OwnerUserId != userId)
            throw AppException.Forbidden(
                "Solo el responsable de la empresa de la plaza puede validar las horas de la bitácora.", "not_responsible");

        var reviewed = await firebase.Db.RunTransactionAsync(async tx =>
        {
            var entryRef = logEntries.DocumentRef(id);
            var entrySnap = await tx.GetSnapshotAsync(entryRef);
            if (!entrySnap.Exists) throw AppException.NotFound("El registro no existe.");
            
            var entry = entrySnap.ConvertTo<LogEntry>();
            if (entry.CompanyId != companyId) throw AppException.NotFound("El registro no existe.");

            if (entry.IsLocked || entry.Status == EntryStatus.Validated)
                throw AppException.Conflict(
                    "Estas horas ya fueron validadas y no se pueden modificar.", "entry_locked");

            if (entry.Status != EntryStatus.Pending)
                throw AppException.Conflict(
                    "Este registro ya fue rechazado. El estudiante debe corregirlo y reenviarlo.", "entry_not_pending");

            var internshipRef = internships.DocumentRef(entry.InternshipId);
            var internship = (await tx.GetSnapshotAsync(internshipRef)).ConvertTo<Internship>();
            EnsureInProgress(internship);

            var now = DateTime.UtcNow;
            entry.ReviewedBy = userId;
            entry.ReviewedAt = now;
            entry.ReviewComment = request.comment?.Trim();
            entry.UpdatedAt = now;
            
            internship.PendingHours = R(Math.Max(0, internship.PendingHours - entry.Hours));

            string title, message;
            var dateText = entry.Date.ToString("dd/MM/yyyy");

            if (request.Approve)
            {
                entry.Status = EntryStatus.Validated;
                entry.IsLocked = true; 
                internship.ValidatedHours = R(internship.ValidatedHours + entry.Hours);
                
                title = "Horas validadas";
                message = $"{internship.CompanyName} validó {entry.Hours} horas del {dateText}.";
            }
            else
            {
                entry.Status = EntryStatus.Rejected;
                internship.RegisteredHours = R(Math.Max(0, internship.RegisteredHours - entry.Hours));
                
                title = "Horas rechazadas";
                message = $"{internship.CompanyName} rechazó {entry.Hours} horas del {dateText}: {entry.ReviewComment}";
            }
            
            tx.Set(entryRef, entry);
            tx.Update(internshipRef, CounterUpdate(internship));
            notifications.AddTo(tx, entry.StudentId, AppConstants.NotificationType.HoursReviewed,
                title, message, entry.InternshipId);

            return entry;
        });

        return LogEntryDto.From(reviewed);
    }

    private static Dictionary<string, object> CounterUpdate(Internship i) => new()
    {
        ["RegisteredHours"] = R(i.RegisteredHours),
        ["ValidatedHours"] = R(i.ValidatedHours),
        ["PendingHours"] = R(i.PendingHours),
        ["UpdatedAt"] = DateTime.UtcNow
    };
    
     private static DateTime ToUtcDate(DateTime value)
     {
         var date = DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
         if (date > DateTime.UtcNow.Date)
             throw AppException.BadRequest("No puedes registrar actividades con fecha futura.", "future_date");
         return date;
     }
    
     private static void EnsureInProgress(Internship internship)
     {
         if (internship.Status != AppConstants.InternshipStatus.InProgress)
             throw AppException.Conflict("La práctica no está en curso.", "internship_not_in_progress");
     }
     
     private static void EnsureNotLocked(LogEntry entry)
     {
         if (entry.IsLocked || entry.Status == EntryStatus.Validated)
             throw AppException.Conflict(
                 "Las horas validadas no se pueden modificar ni eliminar.", "entry_locked");
     }

     private static void EnsureDailyLimit(List<LogEntry> entries, DateTime date, double hours, string? exceptId)
     {
         var sameDay = entries
             .Where(e => e.Id != exceptId && e.Date.Date == date.Date && e.Status != EntryStatus.Rejected)
             .Sum(e => e.Hours);

         if (R(sameDay + hours) > MaxHoursPerDay)
             throw AppException.Conflict(
                 $"No puedes registrar más de {MaxHoursPerDay} horas en un mismo día " +
                 $"(ya tienes {sameDay} horas ese día).", "daily_limit");
     }
     
     private static void EnsureNotOverRequired(Internship internship)
     {
         if (internship.RegisteredHours > internship.RequiredHours)
             throw AppException.Conflict(
                 "Con este registro superarías las horas requeridas de tu práctica.", "over_required_hours");
     }
}