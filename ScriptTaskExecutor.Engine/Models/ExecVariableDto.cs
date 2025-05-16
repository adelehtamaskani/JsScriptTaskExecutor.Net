using ScriptTaskExecutor.Engine.DataTypes;

namespace ScriptTaskExecutor.Engine.Models
{
    public class ExecVariableDto
    {
        public string Name { get; set; }
        public string? Value { get; set; }
        public DataTypesEnum Type { get; set; }
    }


}
