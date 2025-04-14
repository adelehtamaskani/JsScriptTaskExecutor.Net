using Microsoft.Extensions.Logging;
using Moq;
using ScriptTaskExecutor.Net.Models.MockData;

namespace ScriptTaskExecutor.Net.Test
{
    public class ScriptTaskExecutorTest
    {
        [Theory]
        [ClassData(typeof(MoqData))]
        public void ExecuteScript_Test(ScriptTaskExecutorDto data)
        {
            // arrange
            var logger = new Mock<ILogger<Models.ScriptExecutor.ScriptTaskExecutor>>();
            var executor = new Models.ScriptExecutor.ScriptTaskExecutor(logger.Object);

            // act
            var result = executor.ExecuteScript(data.Script, data.InputVariables, data.OutputVariables, data.TimeoutMs);

            // assert
            Assert.NotNull(result);

            Assert.IsType<Dictionary<string, object?>>(result);

            Assert.Equal<Dictionary<string, object?>>(data.Outputs, result, new DictionaryComparer());
        }

        
    }
}