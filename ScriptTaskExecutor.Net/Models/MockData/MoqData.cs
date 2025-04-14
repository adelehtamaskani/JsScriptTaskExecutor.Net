using ScriptTaskExecutor.Net.Models.DataTypes;
using System.Collections;

namespace ScriptTaskExecutor.Net.Models.MockData
{
    public class MoqData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        x += 1;
                        var z = (x + y)*2 + 1;
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                        {"x", (DataTypesEnum.Int16, 2) },
                        {"y", (DataTypesEnum.Int16, 1) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"z", DataTypesEnum.Int16 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"z", 9 }
                    },
                    TimeoutMs = 60,
                }
            };
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class ScriptTaskExecutorDto
    {
        public string Script { get; set; }
        public Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> InputVariables {get;set;}
        public Dictionary<string, DataTypesEnum> OutputVariables {get;set;}
        public int TimeoutMs {get;set;}
        public Dictionary<string, object?> Outputs {get;set;}
    }
}
