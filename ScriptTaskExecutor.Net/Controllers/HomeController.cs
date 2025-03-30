using Microsoft.AspNetCore.Mvc;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using Microsoft.CodeAnalysis.Scripting;
using Newtonsoft.Json;
using ScriptTaskExecutor.Net.Models;
using ScriptTaskExecutor.Net.Models.Entities;
using System.Diagnostics;
using System.Dynamic;
using System.Text.Json;

namespace ScriptTaskExecutor.Net.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            using (var engine = new V8ScriptEngine())
            {
                string javascriptCode = @"
            function add(a, b) {
                if(!isNaN(a) && !isNaN(b)){
                    return a + b;
                }
                return 'Addition is only possible for numbers. Check your input parameters';
                }
            function stringManipulation(inputString){
                return inputString.toLowerCase()+'\n'+ inputString.toUpperCase()+'\n String Length:'+inputString.length;
                }
                    ";

                var inputString = "I am running JS in C# environment using V8 Engine.";
                var stringfnCall = $"stringManipulation('{inputString}')";
                var stringResult = engine.Evaluate(javascriptCode + stringfnCall);
                Console.WriteLine($"stringResult : {stringResult}");

                var mathfnCall1 = " add(2, 33);";
                var mathfnCall12 = " add(2, '3');";
                var mathResult = engine.Evaluate(javascriptCode + mathfnCall1);
                Console.WriteLine($"\nmathResult1 : {mathResult}");
                mathResult = engine.Evaluate(javascriptCode + mathfnCall12);
                Console.WriteLine($"\nmathResult2 : {mathResult}");

                engine.Script.input = 5;
                engine.Script.message = "test";
                string script = @"
                    input = input * 2;
                    message = message + ' Updated!';
                    input
                ";

                var scriptResult = engine.Evaluate(script);
                Console.WriteLine($"\nmathResult2 : {scriptResult}");

            }
            return View();
        }

        public IActionResult Privacy()
        {
            using (var engine = new V8ScriptEngine()) // Create the script engine
            {
                var results = new Dictionary<string, object>();

                engine.Script["name"] = "test";
                engine.Script["age"] = 1;


                engine.Execute(@"
                // Modify the object properties
                    name = 'Bob';  // Change the name
                    age = age + 1;  // Increment the age
                    var country = 'Canada';  // Change the country
                    var city = 'Toronto';  // Add a new property
                    
                ");

                var outputVariables = new Dictionary<string, Type>
                {
                    { "result", typeof(int) },   // انتظار داریم double باشد
                    { "name", typeof(string) },   // انتظار داریم string باشد
                    { "country", typeof(string) },         // انتظار داریم int باشد (بررسی ناسازگاری)
                    { "family", typeof(string) },         // انتظار داریم int باشد (بررسی ناسازگاری)
                    { "age", typeof(int) },         // انتظار داریم int باشد (بررسی ناسازگاری)
                };

                foreach (var (name, expectedType) in outputVariables)
                {
                    try
                    {
                        // دریافت مقدار خروجی
                        var value = engine.Script.GetProperty(name);

                        // مدیریت حالت null
                        if (value == null)
                        {
                            results[name] = null;  // متغیر خروجی مقدار null دارد
                            continue;
                        }

                        // مدیریت حالت undefined
                        if (value is Undefined)
                        {
                            results[name] = $"Variable '{name}' not found.";
                            continue;
                        }

                        try
                        {
                            // تبدیل به نوع مورد انتظار
                            var convertedValue = Convert.ChangeType(value, expectedType);
                            results[name] = convertedValue;
                        }
                        catch (Exception)
                        {
                            results[name] = $"Type mismatch: Expected {expectedType}, got {value?.GetType()}";
                        }
                    }
                    catch (ScriptEngineException)
                    {
                        results[name] = $"Variable '{name}' not found.";
                    }
                }

                var initialObject = new Dictionary<string, object>
                {
                    { "name", "Alice" },
                    { "age", 25 },
                    { "country", "USA" }
                };

                // Step 2: Serialize the list of key-value pairs to a JSON string
                string jsonString = JsonConvert.SerializeObject(initialObject);

                // Step 3: Deserialize the JSON string into a dynamic object
                var dynamicObject = JsonConvert.DeserializeObject<ExpandoObject>(jsonString);

                //// Define the initial object in C# as a dynamic type
                //dynamic initialObject = new System.Dynamic.ExpandoObject();
                //initialObject.name = "Alice";
                //initialObject.age = 25;
                //initialObject.country = "USA";

                // Pass the initial object to JavaScript
                engine.Script.initialObject = dynamicObject;

                // Define the JavaScript function that modifies the object
            //    engine.Execute(@"
            //    function modifyObject(obj) {
            //        // Modify the object properties
            //        obj.name = 'Bob';  // Change the name
            //        obj.age = obj.age + 1;  // Increment the age
            //        obj.country = 'Canada';  // Change the country
            //        obj.city = 'Toronto';  // Add a new property
            //        return obj;  // Return the modified object
            //    }
            //");
                engine.Execute(@"
                // Modify the object properties
                    initialObject.name = 'Bob';  // Change the name
                    initialObject.age = initialObject.age + 1;  // Increment the age
                    initialObject.country = 'Canada';  // Change the country
                    initialObject.city = 'Toronto';  // Add a new property
                    
            ");
                // Call the JavaScript function and get the modified object
                //var modifiedObject = engine.Script.modifyObject(engine.Script.initialObject);
                
                // Retrieve the modified object from the engine
                dynamic modifiedObject = engine.Script.initialObject;
                // Iterate through the modified object and print its properties
                Console.WriteLine("Modified Object Properties:");
                foreach (var property in modifiedObject)
                {
                    // Display property name and value
                    Console.WriteLine($"{property.Key}: {property.Value}");
                }

            } // The 'using' statement ensures the engine is disposed of properly
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class MyClass  // Example of a simple class to expose
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
