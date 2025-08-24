using ScriptTaskExecutor.Engine.DataTypes;
using System.Collections;
using System.Text.Json;

namespace ScriptTaskExecutor.Net.Test.MockData
{
    public class MoqData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            // Example #1: Simple Addition
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        result = a + b
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        { "a", (DataTypesEnum.Int32, 5) },
                        { "b", (DataTypesEnum.Int32, 10) }
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"result", DataTypesEnum.Int32 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"result", 15 },
                    },
                }
            };

            // Example #2: String Manipulation
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        fullName = firstName + ' ' + lastName;
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        { "firstName", (DataTypesEnum.String, "John") },
                        { "lastName", (DataTypesEnum.String, "Doe") }
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"fullName", DataTypesEnum.String },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"fullName", "John Doe" },
                    },
                }
            };

            // Example #3: Boolean Logic
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        isAdult = age >= 18;
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        { "age", (DataTypesEnum.Int32, 21) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"isAdult", DataTypesEnum.Boolean },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"isAdult", true },
                    },
                }
            };

            // Example #4: Date Parsing
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        year = new Date(date).getFullYear();
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        { "date", (DataTypesEnum.String, "2024-04-18") },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"year", DataTypesEnum.Int32 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"year", 2024 },
                    },
                }
            };

            // Example #5: Array Length
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        //let jsArray = Array.from(fruits); // if data is a .NET array, convert it to js array to use some properties like length or some JavaScript functions like forEach and reduce
                        //count = jsArray.length
                        count = fruits.length       // the conversion is not required now, this convertion handled by engine
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        { "fruits", (DataTypesEnum.List, new List<string> { "apple", "banana", "orange", "grape" } ) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"count", DataTypesEnum.Int32 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"count", 4 },
                    },
                }
            };

            // Example #6: Get Specific Index of an Array
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        element = array[index];
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        { "array", (DataTypesEnum.Object, new object[] { "apple", "banana", "cherry" }) },
                        {"index", (DataTypesEnum.Int16, 0) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"element", DataTypesEnum.String },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"element", "apple" },
                    },
                }
            };

            // Example #7 : Get Specific Index of an Array of objects
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        value = items[index];
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        {
                            "items", (DataTypesEnum.List, new List<object>
                            {
                                new { name = "Alice", age = 30 },
                                new { name = "Bob", age = 25 },
                                new { name = "Charlie", age = 35 }
                            })
                        },
                        {"index", (DataTypesEnum.Int16, 0) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"value", DataTypesEnum.Object },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"value", new { name = "Alice", age = 30 } },
                    },
                }
            };

            // Example #8: Get Property from Specific Index of Object Array
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        value = items[index].name;
                    ", InputVariables = new Dictionary<string, (DataTypesEnum, object?)>
                    {
                        {
                            "items", (DataTypesEnum.List, new List<object>
                            {
                                new { name = "Alice", age = 30 },
                                new { name = "Bob", age = 25 },
                                new { name = "Charlie", age = 35 }
                            })
                        },
                        {"index", (DataTypesEnum.Int16, 1) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"value", DataTypesEnum.String },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"value", "Bob" },
                    },
                }
            };

            // Example #9 : math expression 1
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
                        {"x", DataTypesEnum.Int32 },
                        {"z", DataTypesEnum.Int32 },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"x", 3 },
                        {"z", 9 },
                    },
                }
            };

            // Example #10 : math expression 2
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        var x = Math.pow(base, exponent)
                        var y = Math.round(Math.sqrt(x) * 100) / 100
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                        {"base", (DataTypesEnum.Int16, 2) },
                        {"exponent", (DataTypesEnum.Int16, 3) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"x", DataTypesEnum.Int32 },
                        {"y", DataTypesEnum.Double },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"x", 8 },
                        {"y", 2.83 },
                    },
                }
            };

            // Example #11 : inject reusable script library (dayjs.min.js)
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
                        {"formattedDate", DateTime.Now.ToString("yyyy-MM-dd") },
                    },
                    LibraryFiles = new List<string>
                    {
                        "dayjs.min.js" // File names relative to the 'Libraries' folder
                    },
                }
            };

            // Example #12:  Chunk an array into groups using lodash library
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        result = _.chunk(arr, step);
                        //result = [[1, 2], [3, 4]].map(inner => inner.slice());
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                        {"arr", (DataTypesEnum.List, new List<int> {1, 2, 3, 4 }) },
                        {"step", (DataTypesEnum.Int16, 2) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"result", DataTypesEnum.List },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"result", new List<List<int>>
                            {
                                new List<int>{ 1, 2 },
                                new List<int>{ 3, 4 }
                            }
                        },
                    },
                    LibraryFiles = new List<string>
                    {
                        "lodash.min.js" // File names relative to the 'Libraries' folder
                    },
                }
            };

            // Example #13: Merge two objects using lodash library
            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        obj1 = JSON.parse(obj1);
                        obj2 = JSON.parse(obj2);
                        mergedObj = JSON.stringify( _.merge(obj1, obj2));
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                        {"obj1", (DataTypesEnum.Object, JsonSerializer.Serialize(new { a = 1 })) },
                        {"obj2", (DataTypesEnum.Object, JsonSerializer.Serialize(new { b = 2 })) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"mergedObj", DataTypesEnum.String },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"mergedObj", JsonSerializer.Serialize(new { a = 1, b = 2 }) },
                    },
                    LibraryFiles = new List<string>
                    {
                        "lodash.min.js" // File names relative to the 'Libraries' folder
                    },
                }
            };

            yield return new object[]
            {
                new ScriptTaskExecutorDto
                {
                    Script = @"
                        mergedObj = _.merge(obj1, obj2);
                    ", InputVariables = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
                    {
                        {"obj1", (DataTypesEnum.Object, new { a = 1 }) },
                        {"obj2", (DataTypesEnum.Object, new { b = 2 }) },
                    }, OutputVariables = new Dictionary<string, DataTypesEnum>
                    {
                        {"mergedObj", DataTypesEnum.Object },
                    }, Outputs = new Dictionary<string, object?>
                    {
                        {"mergedObj", new { a = 1, b = 2 }},

                    },
                    LibraryFiles = new List<string>
                    {
                        "lodash.min.js" // File names relative to the 'Libraries' folder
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
        public int TimeoutMs { get; set; } = 30;
        public Dictionary<string, object?> Outputs {get;set;}
        public List<string>? LibraryFiles { get; set; }
    }
}
