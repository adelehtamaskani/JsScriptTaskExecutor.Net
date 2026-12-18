namespace ScriptTaskExecutor.Net
{
    /// <summary>
    /// Configuration options bound from the <c>ScriptTask</c> section in <c>appsettings.json</c> for the sample MVC app.
    /// </summary>
    public class ScriptTaskSettingsDto
    {
        /// <summary>
        /// Directory path where uploaded JavaScript library files are stored.
        /// </summary>
        public string LibrariesPath { get; set; } = string.Empty;

        /// <summary>
        /// List of permitted library file extensions (case-insensitive). Default is <c>[".js"]</c>.
        /// </summary>
        public List<string> AllowedExtensions { get; set; } = new() { ".js" };

        /// <summary>
        /// Maximum allowed library file size in bytes. Default is 5 MB (5,242,880 bytes).
        /// </summary>
        public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
    }
}
