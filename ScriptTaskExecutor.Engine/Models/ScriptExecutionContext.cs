
using ScriptTaskExecutor.Engine.DataTypes;

namespace ScriptTaskExecutor.Engine.Models
{
    /// <summary>
    /// Encapsulates all inputs, expected outputs, external libraries, and runtime constraints for a single script execution.
    /// </summary>
    public class ScriptExecutionContext
    {
        /// <summary>
        /// JavaScript source code to execute.
        /// </summary>
        public string Script { get; set; } = string.Empty;

        /// <summary>
        /// Input variables (name, type, and default value).
        /// </summary>
        public Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> Inputs { get; set; }
            = new();

        /// <summary>
        /// Output variables (name and expected type).
        /// </summary>
        public Dictionary<string, DataTypesEnum> Outputs { get; set; } = new();

        /// <summary>
        /// Optional schema-less input variables (name and value) injected without explicit type declarations.
        /// </summary>
        public Dictionary<string, object?>? DynamicInputs { get; set; }

        /// <summary>
        /// Optional schema-less output variable names to extract without strict type validation.
        /// </summary>
        public List<string>? DynamicOutputs { get; set; }

        /// <summary>
        /// Optional list of library filenames to inject before script execution. (only js files supported)
        /// </summary>
        public List<string>? Libraries { get; set; }

        /// <summary>
        /// Maximum execution time in milliseconds (default is 30ms).
        /// </summary>
        public int TimeoutMs { get; set; } = 30;
    }

}
