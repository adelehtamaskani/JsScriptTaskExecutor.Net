namespace ScriptTaskExecutor.Net
{
    public class ScriptTaskSettingsDto
    {
        public string LibrariesPath { get; set; } = string.Empty;
        public List<string> AllowedExtensions { get; set; } = new() { ".js" };
        public long MaxFileSize { get; set; } = 5 * (1024 * 1024); // Default 5 MB
    }
}
