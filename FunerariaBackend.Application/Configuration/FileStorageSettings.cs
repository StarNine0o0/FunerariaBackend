namespace FunerariaBackend.Application.Configuration;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    public string BasePath { get; set; } = "wwwroot/uploads";
    public long MaxFileSizeBytes { get; set; } = 7 * 1024 * 1024; // 7 MB
    public string[] AllowedExtensions { get; set; } = [".pdf", ".jpg", ".jpeg", ".png"];
}