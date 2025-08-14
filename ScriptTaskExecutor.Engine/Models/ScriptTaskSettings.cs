namespace ScriptTaskExecutor.Engine.Models
{
    public class ScriptTaskSettings
    {
        public string LibrariesPath { get; set; } = string.Empty;
        internal List<string> AllowedExtensions { get; } = new() { ".js" };
        internal long MaxFileSize { get; } = 5 * (1024 * 1024); // Default 5 MB
    }
}
