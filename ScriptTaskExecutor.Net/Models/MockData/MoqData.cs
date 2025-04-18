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
                        {"x", DataTypesEnum.Int16 },
                        {"z", DataTypesEnum.Int16 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"x", 3 },
                        {"z", 9 },
                    },
                }
            };

            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        let x = Math.pow(base, exponent)
                        let y = Math.sqrt(x)
                        globalThis.x = x
                        globalThis.y = y
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                        {"base", (DataTypesEnum.Int16, 2) },
                        {"exponent", (DataTypesEnum.Int16, 2) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"x", DataTypesEnum.Int16 },
                        {"y", DataTypesEnum.Int16 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"x", 4 },
                        {"y", 2 },
                    },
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
