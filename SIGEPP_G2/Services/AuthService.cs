using FirebaseAdmin.Auth;
using SIGEPP_G2.Constants;
using SIGEPP_G2.DTOs.Auth;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class AuthService(
    FirebaseAuth firebaseAuth,
    FirebaseAuthRestClient firebaseAuthRest,
    FirebaseService firebase,
    ITokenService tokenService,
    IFirestoreRepository<AppUser> users,
    IFirestoreRepository<Company> companies,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponse> RegisterStudentAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var uid = await CreateFirebaseUserAsync(email, request.Password, request.FullName.Trim());

        var user = new AppUser
        {
            Id = uid,
            Email = email,
            FullName = request.FullName.Trim(),
            Role = AppConstants.Roles.Student,
            Career = request.Career.Trim(),
            AccountNumber = request.AccountNumber.Trim(),
            Phone = request.Phone?.Trim(),
            IsEnabledForInternship = false, // lo habilita la coordinación
            IsActive = true
        };
        try
        {
            await users.SetAsync(uid, user);
        }
        catch
        {
            await TryDeleteFirebaseUserAsync(uid);
            throw;
        }

        return await BuildAuthResponseAsync(user);
    }
    
    public async Task<AuthResponse> RegisterCompanyAsync(RegisterCompanyRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var uid = await CreateFirebaseUserAsync(email, request.Password, request.ContactName.Trim());

        var companyRef = companies.Collection.Document(); 
        var company = new Company
        {
            Id = companyRef.Id,
            Name = request.CompanyName.Trim(),
            ContactName = request.ContactName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            Description = request.Description?.Trim(),
            OwnerUserId = uid,
            ApprovalStatus = AppConstants.CompanyStatus.Pending,
            IsActive = true
        };

        var user = new AppUser
        {
            Id = uid,
            Email = email,
            FullName = request.ContactName.Trim(),
            Role = AppConstants.Roles.Company,
            CompanyId = companyRef.Id,
            Phone = request.Phone.Trim(),
            IsActive = true
        };

        try
        {
            var batch = firebase.Db.StartBatch();
            batch.Set(users.DocumentRef(uid), user);
            batch.Set(companyRef, company);
            await batch.CommitAsync();
        }
        catch
        {
            await TryDeleteFirebaseUserAsync(uid);
            throw;
        }

        return await BuildAuthResponseAsync(user);
    }
    
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var uid = await firebaseRest.SignInWithPasswordAsync(NormalizeEmail(request.Email), request.Password);

        var user = await users.GetByIdAsync(uid)
                   ?? throw AppException.Unauthorized("La cuenta no tiene un perfil en el sistema.", "profile_not_found");

        EnsureActive(user);
        return await BuildAuthResponseAsync(user);
    }
    public async Task<AuthResponse> RefreshAsync(string userId)
    {
        var user = await GetActiveUserAsync(userId);
        return await BuildAuthResponseAsync(user);
    }

    public async Task<UserDto> GetCurrentUserAsync(string userId)
    {
        var user = await GetActiveUserAsync(userId);
        return await ToDtoAsync(user);
    }

    public Task ForgotPasswordAsync(string email) =>
        firebaseRest.SendPasswordResetAsync(NormalizeEmail(email));

    // ---------------------------------------------------------------- Helpers

    private async Task<AppUser> GetActiveUserAsync(string userId)
    {
        var user = await users.GetByIdAsync(userId)
                   ?? throw AppException.Unauthorized("El usuario ya no existe.", "user_not_found");
        EnsureActive(user);
        return user;
    }

    private static void EnsureActive(AppUser user)
    {
        if (!user.IsActive)
            throw AppException.Forbidden("Tu cuenta está desactivada. Contacta a la coordinación de prácticas.", "account_inactive");
    }

    private async Task<AuthResponse> BuildAuthResponseAsync(AppUser user)
    {
        var (token, expiresAt) = tokenService.CreateToken(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = await ToDtoAsync(user)
        };
    }

    private async Task<UserDto> ToDtoAsync(AppUser user)
    {
        var dto = new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role,
            IsActive = user.IsActive,
            Career = user.Career,
            AccountNumber = user.AccountNumber,
            IsEnabledForInternship = user.IsEnabledForInternship,
            CompanyId = user.CompanyId
        };

        if (user.Role == AppConstants.Roles.Company && !string.IsNullOrWhiteSpace(user.CompanyId))
        {
            var company = await companies.GetByIdAsync(user.CompanyId);
            dto.CompanyName = company?.Name;
            dto.CompanyApprovalStatus = company?.ApprovalStatus;
        }

        return dto;
    }

    private async Task<string> CreateFirebaseUserAsync(string email, string password, string displayName)
    {
        try
        {
            var record = await firebaseAuth.CreateUserAsync(new UserRecordArgs
            {
                Email = email,
                Password = password,
                DisplayName = displayName
            });
            return record.Uid;
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.EmailAlreadyExists)
        {
            throw AppException.Conflict("Ya existe una cuenta con ese correo.", "email_in_use");
        }
    }

    private async Task TryDeleteFirebaseUserAsync(string uid)
    {
        try
        {
            await firebaseAuth.DeleteUserAsync(uid);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo revertir el usuario de Firebase {Uid}", uid);
        }
    }
    
    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}