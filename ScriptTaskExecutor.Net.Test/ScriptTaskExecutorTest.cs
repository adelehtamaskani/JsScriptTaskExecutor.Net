using Microsoft.Extensions.Logging;
using Moq;
using ScriptTaskExecutor.Engine.DataTypes;
using ScriptTaskExecutor.Engine.Executors;
using ScriptTaskExecutor.Engine.Models;
using ScriptTaskExecutor.Net.Test.MockData;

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
            if (data.LibraryFiles != null && data.LibraryFiles.Any())
            {
                foreach (var file in data.LibraryFiles)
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
                Libraries = data.LibraryFiles,
                TimeoutMs = data.TimeoutMs
            });

            // assert
            Assert.NotNull(result);

            Assert.IsType<Dictionary<string, object?>>(result);

            Assert.Equal<Dictionary<string, object?>>(data.Outputs, result, new DictionaryComparer());
        }

        /// <summary>
        /// Verifies that the executor throws an <see cref="OperationCanceledException"/> and interrupts V8
        /// when script execution exceeds the specified timeout. Uses an infinite loop script to simulate long execution.
        /// </summary>
        [Fact]
        public async Task ExecuteScript_ShouldThrowTimeout_WhenScriptTakesTooLong()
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
                Inputs = new(),
                Outputs = new(),
                TimeoutMs = 100,  // set short timeout
            };

            // act and assert
            await Assert.ThrowsAsync<OperationCanceledException>(() => executor.ExecuteScript(context));
        }

        /// <summary>
        /// Verifies that an external <see cref="CancellationToken"/> interrupts script execution cleanly.
        /// </summary>
        [Fact]
        public async Task ExecuteScript_ShouldThrowOperationCanceled_WhenCancellationTokenTriggered()
        {
            // arrange
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings());
            using var cts = new CancellationTokenSource(50);

            var context = new ScriptExecutionContext
            {
                Script = "while (true) {}",
                Inputs = new(),
                Outputs = new(),
                TimeoutMs = 5000
            };

            // act and assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => executor.ExecuteScript(context, cts.Token));
        }

        /// <summary>
        /// Verifies that path traversal attempts in library filenames are rejected with <see cref="UnauthorizedAccessException"/>.
        /// </summary>
        [Theory]
        [InlineData("../secret.js")]
        [InlineData(@"..\..\appsettings.json")]
        [InlineData(@"C:\Windows\System32\evil.js")]
        public async Task ExecuteScript_ShouldThrowUnauthorizedAccess_WhenLibraryPathEscapesRoot(string maliciousLibrary)
        {
            // arrange
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var pathToLibraries = FindSolutionRelativePath(@"ScriptTaskExecutor.Net\Libraries");
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings { LibrariesPath = pathToLibraries });

            var context = new ScriptExecutionContext
            {
                Script = "var x = 1;",
                Inputs = new(),
                Outputs = new(),
                Libraries = new List<string> { maliciousLibrary },
                TimeoutMs = 500
            };

            // act and assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => executor.ExecuteScript(context));
        }

        /// <summary>
        /// Verifies that unbounded recursion is stopped by <see cref="ScriptTaskSettings.MaxStackUsageBytes"/> without crashing the host process.
        /// </summary>
        [Fact]
        public async Task ExecuteScript_ShouldThrowScriptEngineException_WhenStackLimitExceeded()
        {
            // arrange
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings
            {
                MaxStackUsageBytes = 128 * 1024
            });

            var context = new ScriptExecutionContext
            {
                Script = "function recurse() { return recurse(); } recurse();",
                Inputs = new(),
                Outputs = new(),
                TimeoutMs = 1000
            };

            // act and assert
            await Assert.ThrowsAnyAsync<Exception>(() => executor.ExecuteScript(context));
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

        [Fact]
        public async Task ExecuteScript_ShouldConvertSafeNumericNarrowing_WhenValueFitsTargetType()
        {
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings());

            var context = new ScriptExecutionContext
            {
                Script = "var x = Math.pow(base, exponent); var y = Math.sqrt(x);",
                Inputs = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                {
                    { "base", (DataTypesEnum.Int16, (short)2) },
                    { "exponent", (DataTypesEnum.Int16, (short)2) },
                },
                Outputs = new Dictionary<string, DataTypesEnum>
                {
                    { "x", DataTypesEnum.Int16 },
                    { "y", DataTypesEnum.Int16 },
                },
                TimeoutMs = 1000,
            };

            var results = await executor.ExecuteScript(context);

            Assert.Equal((short)4, Assert.IsType<short>(results["x"]));
            Assert.Equal((short)2, Assert.IsType<short>(results["y"]));
        }

        [Theory]
        [InlineData("var x = 4.5;")]
        [InlineData("var x = 40000;")]
        public async Task ExecuteScript_ShouldThrow_WhenNumericNarrowingHasFractionOrOverflow(string script)
        {
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings());

            var context = new ScriptExecutionContext
            {
                Script = script,
                Inputs = new(),
                Outputs = new Dictionary<string, DataTypesEnum>
                {
                    { "x", DataTypesEnum.Int16 },
                },
                TimeoutMs = 1000,
            };

            var ex = await Assert.ThrowsAsync<Exception>(() => executor.ExecuteScript(context));
            Assert.Contains("Type mismatch", ex.Message);
        }

        [Fact]
        public async Task ExecuteScript_ShouldSupportDynamicMode_WithDynamicInputsAndOutputs()
        {
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings());

            var context = new ScriptExecutionContext
            {
                Script = @"
                    var summary = {
                        user: profile.name,
                        total: items.reduce((a, b) => a + b, 0)
                    };
                    var doubled = items.map(x => x * 2);
                    var count = items.length;
                ",
                DynamicInputs = new Dictionary<string, object?>
                {
                    { "profile", new { name = "Alice" } },
                    { "items", new[] { 1, 2, 3 } },
                },
                DynamicOutputs = new List<string> { "summary", "doubled", "count" },
                TimeoutMs = 1000,
            };

            var results = await executor.ExecuteScript(context);

            var summary = Assert.IsType<Dictionary<string, object?>>(results["summary"]);
            Assert.Equal("Alice", summary["user"]);
            Assert.Equal(6, summary["total"]);

            var doubled = Assert.IsType<List<object?>>(results["doubled"]);
            Assert.Equal(new object?[] { 2, 4, 6 }, doubled);

            Assert.Equal(3, results["count"]);
        }

        [Fact]
        public async Task ExecuteScript_ShouldSupportDynamicEnum_InTypedInputsAndOutputs()
        {
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings());

            var context = new ScriptExecutionContext
            {
                Script = "var outObj = { greeting: 'Hi ' + name }; var outNull = null;",
                Inputs = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                {
                    { "name", (DataTypesEnum.Dynamic, "Bob") },
                },
                Outputs = new Dictionary<string, DataTypesEnum>
                {
                    { "outObj", DataTypesEnum.Dynamic },
                    { "outNull", DataTypesEnum.Dynamic },
                },
                TimeoutMs = 1000,
            };

            var results = await executor.ExecuteScript(context);

            var outObj = Assert.IsType<Dictionary<string, object?>>(results["outObj"]);
            Assert.Equal("Hi Bob", outObj["greeting"]);
            Assert.Null(results["outNull"]);
        }

        [Fact]
        public void ConvertToType_ShouldParseJsonOrFallbackToString_ForDynamicType()
        {
            var numericJson = DataTypeHelper.ConvertToType("42", DataTypesEnum.Dynamic);
            var plainText = DataTypeHelper.ConvertToType("hello world", DataTypesEnum.Dynamic);

            Assert.IsType<System.Text.Json.JsonElement>(numericJson);
            Assert.Equal("hello world", plainText);
        }

        [Fact]
        public async Task ExecuteScript_ShouldCacheLibraryAndReloadWhenModified()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), $"ste_lib_cache_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            var libPath = Path.Combine(tempDir, "helper.js");

            try
            {
                await File.WriteAllTextAsync(libPath, "function getValue() { return 10; }");

                var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
                var settings = new ScriptTaskSettings { LibrariesPath = tempDir };
                var executor = new JsScriptTaskExecutor(logger.Object, settings);

                var context = new ScriptExecutionContext
                {
                    Script = "var result = getValue();",
                    Outputs = new Dictionary<string, DataTypesEnum> { { "result", DataTypesEnum.Int32 } },
                    Libraries = new List<string> { "helper.js" },
                    TimeoutMs = 1000,
                };

                var firstRun = await executor.ExecuteScript(context);
                var secondRun = await executor.ExecuteScript(context);
                Assert.Equal(10, firstRun["result"]);
                Assert.Equal(10, secondRun["result"]);

                // Update library file and advance LastWriteTimeUtc to trigger cache invalidation.
                await File.WriteAllTextAsync(libPath, "function getValue() { return 25; }");
                File.SetLastWriteTimeUtc(libPath, DateTime.UtcNow.AddSeconds(2));

                var thirdRun = await executor.ExecuteScript(context);
                Assert.Equal(25, thirdRun["result"]);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, recursive: true);
            }
        }

        [Fact]
        public async Task ExecuteScript_ShouldSerializeNaNWithoutThrowing_InDynamicMode()
        {
            var logger = new Mock<ILogger<JsScriptTaskExecutor>>();
            var executor = new JsScriptTaskExecutor(logger.Object, new ScriptTaskSettings());

            var context = new ScriptExecutionContext
            {
                Script = "var y = x + 1; y = y * 2;",
                Inputs = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                {
                    { "x", (DataTypesEnum.Dynamic, DataTypeHelper.ConvertToType("sara", DataTypesEnum.Dynamic)) },
                },
                Outputs = new Dictionary<string, DataTypesEnum>
                {
                    { "y", DataTypesEnum.Dynamic },
                },
                TimeoutMs = 1000,
            };

            var results = await executor.ExecuteScript(context);
            var serialized = DataTypeHelper.SerializeValue(DataTypesEnum.Dynamic, results["y"]);

            Assert.Equal("\"NaN\"", serialized);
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