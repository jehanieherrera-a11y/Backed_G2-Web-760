namespace SIGEPP_G2.Constants;

public static class AppConstants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Company = "Empresa";
        public const string Student = "Estudiante";
        
        public const string AdminOrCompany = Admin + "," + Company;
    }

    public static class Collections
    {
        public const string Users = "Users";
        public const string Companies = "Companies";
        public const string Positions = "Positions";
        public const string Applications = "Applications";
        public const string Internships = "Internships";
        public const string LogEntries = "LogEntries";
        public const string Careers = "Careers";
        public const string Notifications = "Notifications";
    }
    
    public static class StoragePaths
    {
        public const string ApplicationDocuments = "applications/documents/";
        public const string InternshipsCertificates = "internships/certificates/";
    }

    public static class CompanyStatus
    {
        public const string Pending = "Pendiente";
        public const string Approved = "Aprobada";
        public const string Rejected = "Rechazada";
    }
    
    public static class PositionStatus
    {
        public const string InReview = "En_revision";
        public const string Published = "Publicada"; 
        public const string Closed = "Cerrada";
        public const string Suspended = "Suspendida";
        public const string Rejected = "Rechazada";
    }

    public static class ApplicationStatus
    {
        public const string Sent = "enviada";
        public const string Shortlisted = "preseleccionada";
        public const string Interview = "entrevista";
        public const string Selected = "seleccionada";
        public const string Rejected = "rechazada";
        public const string Accepted = "aceptada";
        public const string OfferDeclined = "oferta_rechazada";
        public const string Cancelled = "cancelada";

        public static readonly string[] Active =
            { Sent, Shortlisted, Interview, Selected };
    }
    
    public static class InternshipStatus
    {
        public const string InProgress = "En_Proceso";
        public const string Finished = "Finalizada";
        public const string Cancelled = "Cancelada";
    }
    
     public static class LogEntryStatus
    {
        public const string Pending = "pendiente";
        public const string Validated = "validada";
        public const string Rejected = "rechazada";
    }

    public static class Modality
    {
        public const string OnSite = "presencial";
        public const string Remote = "remota";
        public const string Hybrid = "hibrida";

        public static readonly string[] All = { OnSite, Remote, Hybrid };
    }

    public static class NotificationType
    {
        public const string ApplicationStatusChanged = "postulacion_actualizada";
        public const string OfferReceived = "oferta_recibida";
        public const string HoursReviewed = "horas_revisadas";
        public const string InternshipClosed = "practica_finalizada";
    }

    public static class Limits
    {
        public const int MaxActiveApplications = 5;
    }
}