using ScriptTaskExecutor.Net.Models.DataTypes;
using System.ComponentModel.DataAnnotations;

namespace ScriptTaskExecutor.Net.Models.Services.ScriptTasks
{
    public class VariableDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Variable Name is required.")]
        public string Name { get; set; }
        public string? DefaultValue { get; set; }

        [Required(ErrorMessage = "Variable Type is required.")]
        public DataTypesEnum Type { get; set; }
        public bool Input { get; set; }
        public bool Output { get; set; }
    }
}
