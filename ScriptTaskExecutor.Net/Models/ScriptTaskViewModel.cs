using ScriptTaskExecutor.Net.Models.Attributes;
using ScriptTaskExecutor.Net.Services.ScriptTasks;
using System.ComponentModel.DataAnnotations;

namespace ScriptTaskExecutor.Net.Models
{
    public class ScriptTaskViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Script Task Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Script Statement is required.")]
        public string Statement { get; set; }

        [UniqueProperty(nameof(VariableDto.Name))]
        public List<VariableDto> Variables { get; set; } = new();
        public List<IFormFile>? UploadedLibraries { get; set; }
        public List<string>? Libraries { get; set; }
    }
}
