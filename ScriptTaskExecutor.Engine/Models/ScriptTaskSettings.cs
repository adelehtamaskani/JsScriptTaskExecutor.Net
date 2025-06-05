namespace ScriptTaskExecutor.Engine.Models
{
    public class ScriptTaskSettings
    {
        public string LibrariesPath { get; set; } = string.Empty;
        public List<string> AllowedExtensions { get; set; } = new();
        public long MaxFileSize { get; set; }
    }
}
