namespace ScriptTaskExecutor.Engine.Models
{
    /// <summary>
    /// Configuration settings and sandbox resource limits for script task execution.
    /// </summary>
    public class ScriptTaskSettings
    {
        /// <summary>
        /// Root directory path containing allowed JavaScript library files.
        /// </summary>
        public string LibrariesPath { get; set; } = string.Empty;

        /// <summary>
        /// Maximum V8 old-space heap size in megabytes to prevent out-of-memory (OOM) crashes in the host process. Default is 64 MB.
        /// </summary>
        public int MaxHeapSizeMb { get; set; } = 64;

        /// <summary>
        /// Maximum V8 young-space heap size in megabytes for short-lived allocations. Default is 16 MB.
        /// </summary>
        public int MaxYoungSpaceSizeMb { get; set; } = 16;

        /// <summary>
        /// Maximum V8 runtime stack usage in bytes to guard against unbounded recursion. Default is 512 KB.
        /// </summary>
        public ulong MaxStackUsageBytes { get; set; } = 512 * 1024;

        /// <summary>
        /// List of permitted library file extensions (case-insensitive). Default is <c>[".js"]</c>.
        /// </summary>
        internal List<string> AllowedExtensions { get; } = new() { ".js" };

        /// <summary>
        /// Maximum allowed library file size in bytes. Default is 5 MB (5,242,880 bytes).
        /// </summary>
        internal long MaxFileSizeBytes { get; } = 5 * 1024 * 1024;
    }
}
