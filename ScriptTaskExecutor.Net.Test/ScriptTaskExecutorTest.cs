using Microsoft.Extensions.Logging;
using Moq;
using ScriptTaskExecutor.Engine.Models;
using ScriptTaskExecutor.Net.Helpers.MockData;

namespace ScriptTaskExecutor.Net.Test
{
    public class ScriptTaskExecutorTest
    {
        [Theory]
        [ClassData(typeof(MoqData))]
        public void ExecuteScript_Test(ScriptTaskExecutorDto data)
        {
            // arrange
            var logger = new Mock<ILogger<ScriptTaskExecutor.Engine.Executors.JsScriptTaskExecutor>>();

            var pathToLibraries = FindSolutionRelativePath(@"ScriptTaskExecutor.Net\Libraries");

            // assert for libraries path
            Assert.True(Directory.Exists(pathToLibraries), "Libraries folder not found.");

            // assert for js files
            if(data.libraryFiles != null && data.libraryFiles.Any())
            {
                foreach (var file in data.libraryFiles)
                {
                    var jsFile = Path.Combine(pathToLibraries, file);
                    Assert.True(File.Exists(jsFile), $"{file} not found.");
                }

            }

            // arrange
            var settings = new ScriptTaskSettings
            {
                LibrariesPath = pathToLibraries
            };

            var executor = new ScriptTaskExecutor.Engine.Executors.JsScriptTaskExecutor(logger.Object, settings);

            // act
            var result = executor.ExecuteScript(new ScriptExecutionContext
            {
                Script = data.Script,
                Inputs = data.InputVariables,
                Outputs = data.OutputVariables,
                Libraries = data.libraryFiles,
                TimeoutMs = data.TimeoutMs
            });

            // assert
            Assert.NotNull(result);

            Assert.IsType<Dictionary<string, object?>>(result);

            Assert.Equal<Dictionary<string, object?>>(data.Outputs, result, new DictionaryComparer());
        }


        string FindSolutionRelativePath(string relativeToSolution)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !dir.GetFiles("*.sln").Any())
                dir = dir.Parent!;

            if (dir == null)
                throw new Exception("Solution root not found.");

            return Path.Combine(dir.FullName, relativeToSolution);
        }

        
    }
}