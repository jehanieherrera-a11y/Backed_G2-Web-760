namespace SIGEPP_G2.Settings;

public class FirebaseSettings
{
    public const string SectionName = "Firebase";
    
    public string ProjectId { get; set; } = string.Empty;
    public string CredentialsPath { get; set; } = "Config/firebase-credentials.json";
    public string StorageBucket { get; set; } = string.Empty;
    public string WebApiKey { get; set; } = string.Empty;
    
    public string GetFullCredentialsPath() =>
        Path.IsPathRooted(CredentialsPath)
            ? CredentialsPath
            : Path.Combine(AppContext.BaseDirectory, CredentialsPath);
}