using Microsoft.Extensions.Logging;
using Moq;
using ScriptTaskExecutor.Engine.DataTypes;
using ScriptTaskExecutor.Engine.Executors;
using ScriptTaskExecutor.Engine.Models;
using ScriptTaskExecutor.Net.Helpers.MockData;

namespace ScriptTaskExecutor.Net.Test
{
    public class ScriptTaskExecutorTest
    {
        /// <summary>
        /// Validates that input variables are correctly mapped to output variables after JavaScript execution,
        /// including library injection if specified. Ensures output results match expected values.
        /// </summary>
        /// <param name="data">Test data including script, inputs, expected outputs, and optional libraries.</param>
        [Theory]
        [ClassData(typeof(MoqData))]
        public async Task ExecuteScript_ShouldCorrectlyMapInputToOutput(ScriptTaskExecutorDto data)
        {
            // arrange
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();

            var pathToLibraries = FindSolutionRelativePath(@"ScriptTaskExecutor.Net\Libraries");

            // assert for libraries path
            Assert.True(Directory.Exists(pathToLibraries), "Libraries folder not found.");

            // assert for Library injection correctness
            if (data.libraryFiles != null && data.libraryFiles.Any())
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

            var executor = new JsScriptTaskExecutor(logger.Object, settings);

            // act
            var result = await executor.ExecuteScript(new ScriptExecutionContext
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

        /// <summary>
        /// Verifies that the executor throws an <see cref="OperationCanceledException"/> when script execution
        /// exceeds the specified timeout. Uses an infinite loop script to simulate long execution.
        /// </summary>
        [Fact]
        public void ExecuteScript_ShouldThrowTimout_WhenScriptTakesTooLong()
        {
            // arrange
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();

            var settings = new ScriptTaskSettings
            {
                LibrariesPath = "", // no libraries needed for this test
            };

            var executor = new JsScriptTaskExecutor(logger.Object, settings);

            var context = new ScriptExecutionContext
            {
                Script = "while (true) {}",  // Infinite loop to simulate timeout
                Inputs = new (),
                Outputs = new (),
                TimeoutMs = 100,  // set short timeout
            };

            // act and assert
            Assert.ThrowsAsync<OperationCanceledException>(() =>  executor.ExecuteScript(context));
            
        }

        /// <summary>
        /// Ensures that an exception is thrown when the script output does not match the expected type.
        /// Simulates a mismatch between the actual output (string) and the expected type (Int32).
        /// </summary>
        [Fact]
        public async Task ExecuteScript_ShouldThrow_WhenOutputTypeDoesNotMatchExpected()
        {
            // arrange
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();

            var settings = new ScriptTaskSettings
            {
                LibrariesPath = "",
            };

            var executor = new JsScriptTaskExecutor(logger.Object, settings);

            var context = new ScriptExecutionContext
            {
                Script = "result = 'this is a string';",
                Inputs = new(),
                Outputs = new Dictionary<string, Engine.DataTypes.DataTypesEnum>
                {
                    {"result", DataTypesEnum.Int32 }, // wrong expected type
                },
                TimeoutMs = 100,
            };

            // act and assert
            var ex = await Assert.ThrowsAsync<Exception>(() => executor.ExecuteScript(context));
            Assert.Contains("Type mismatch", ex.Message);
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