using ScriptTaskExecutor.Net.Models.DataTypes;
using System.Collections;

namespace ScriptTaskExecutor.Net.Models.MockData
{
    public class MoqData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            // Example #1 : math expression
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

            // Example #2 : math expression
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        var x = Math.pow(base, exponent)
                        var y = Math.sqrt(x)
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

            // Example #1 : inject reusable script library
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        formattedDate = dayjs().format('YYYY-MM-DD');
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"formattedDate", DataTypesEnum.String },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"formattedDate", DateTime.Now.ToString("YYYY-MM-DD") },
                    },
                    libraryFiles = new List<string>
                    {
                        "dayjs.min.js" // File names relative to the 'Libraries' folder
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
        public List<string>? libraryFiles { get; set; }
    }
}
