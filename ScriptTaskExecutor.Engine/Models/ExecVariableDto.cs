using ScriptTaskExecutor.Engine.DataTypes;

namespace ScriptTaskExecutor.Engine.Models
{
    /// <summary>
    /// Represents a serialized input or output variable passed to or returned from a script task.
    /// </summary>
    public class ExecVariableDto
    {
        /// <summary>
        /// Variable identifier in the JavaScript global scope.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// String-serialized variable value.
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// Expected data type used for serialization and validation.
        /// </summary>
        public DataTypesEnum Type { get; set; }
    }
}
