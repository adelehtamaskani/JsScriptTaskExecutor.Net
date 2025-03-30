using ScriptTaskExecutor.Net.Models.DataTypes;

namespace ScriptTaskExecutor.Net.Models.ScriptExecutor
{
    public class ExecVariableDto
    {
        public string Name { get; set; }
        public string? Value { get; set; }
        public DataTypesEnum Type { get; set; }
    }


}
