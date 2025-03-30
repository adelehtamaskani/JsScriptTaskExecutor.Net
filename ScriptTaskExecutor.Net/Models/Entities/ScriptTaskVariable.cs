using ScriptTaskExecutor.Net.Models.DataTypes;

namespace ScriptTaskExecutor.Net.Models.Entities
{
    public class ScriptTaskVariable
    {
        public int Id { get; set; }
        public int ScriptTaskId { get; set; }
        public ScriptTask ScriptTask { get; set; }
        public string Name { get; set; }
        public string? DefaultValue { get; set; }
        public DataTypesEnum Type { get; set; }
        public bool Input { get; set; }
        public bool Output { get; set; }
    }
}
