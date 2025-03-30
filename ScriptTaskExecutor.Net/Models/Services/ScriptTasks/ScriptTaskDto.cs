using ScriptTaskExecutor.Net.Models.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ScriptTaskExecutor.Net.Models.Services.ScriptTasks
{
    public class ScriptTaskDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Script Task Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Script Statement is required.")]
        public string Statement { get; set; }
        
        [UniqueProperty(nameof(VariableDto.Name))]
        public List<VariableDto> Variables { get; set; } = new ();
    }
}
