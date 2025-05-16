using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Linq;

namespace ScriptTaskExecutor.Net.Helpers.Extensions
{
    
    public static class ModelStateExtensions
    {
        public static string GetModelStateErrors(this ModelStateDictionary modelState) =>
            string.Join("\n", modelState.SelectMany(kv => kv.Value.Errors.Select(e => $"{kv.Key}: {e.ErrorMessage}")));
    }

}
