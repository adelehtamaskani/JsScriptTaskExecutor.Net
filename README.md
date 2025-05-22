
# JsScriptTaskExecuter.Net

**JsScriptTaskExecuter.Net** is a .NET-based JavaScript task execution engine powered by Microsoft ClearScript V8. It supports safe script execution with input/output variable handling, library injection, timeout control, and is integrated into an MVC web application with full CRUD support for managing scripts.

---

## Features

- Execute JavaScript using the V8 engine (ClearScript)
- Strongly-typed Input/Output variable support
- Inject reusable JavaScript libraries
- Timeout control to prevent long-running scripts
- Clean architecture with services and MVC support
- Unit tested with xUnit
- Web UI for managing script tasks

---

## Domain Entities

```csharp
public class ScriptTask
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Statement { get; set; }
    public ICollection<ScriptTaskVariable> ScriptTaskVariables { get; set; }
}

public class ScriptTaskVariable
{
    public int Id { get; set; }
    public int ScriptTaskId { get; set; }
    public ScriptTask ScriptTask { get; set; }
    public string Name { get; set; }
    public string? DefaultValue { get; set; }
    public DataTypesEnum Type { get; set; }
    public bool Input { get; set; }
    public bool Output { get; set; }
}
```

**Supported `DataTypesEnum`**
- String
- Number
- Boolean
- Object
- List

Use helper methods like DataTypeHelper.GetSystemType() and ScriptResultConverter.ToNativeObject() to ensure type safety and conversion.

## How It Works
The ScriptTaskExecutor class executes JavaScript scripts with support for:

- Initializing input variables (primitive, object, list)

- Loading JS libraries before execution

- Running the script with timeout

- Extracting and validating output variables

**Script Execution Method**
```csharp
public Dictionary<string, object?> ExecuteScript(ScriptExecutionContext context)
```
`ScriptExecutionContext` Definition
```csharp
public class ScriptExecutionContext
{
    public string Script { get; set; }
    public Dictionary<string, (DataTypesEnum Type, object? DefaultValue)> Inputs { get; set; }
    public Dictionary<string, DataTypesEnum> Outputs { get; set; }
    public List<string>? Libraries { get; set; }
    public int TimeoutMs { get; set; } = 30;
}
```
## Sample Usage
``` csharp
var context = new ScriptExecutionContext
{
    Script = "sum = a + b;",
    Inputs = new()
    {
        ["a"] = (DataTypesEnum.Int32, 10),
        ["b"] = (DataTypesEnum.Int32, 20)
    },
    Outputs = new()
    {
        ["sum"] = DataTypesEnum.Int32
    },
    TimeoutMs = 50
};

var executor = new ScriptTaskExecutor(logger, settings);
var result = executor.ExecuteScript(context);

Console.WriteLine(result["sum"]); // Output: 30
```
## Unit Testing
The project includes unit tests using **xUnit** for:

- Input/output mapping

- Type validation

- Timeout enforcement

- Script and library execution

Run tests with:
``` bash
dotnet test
```
## MVC Interface
Web-based UI built with ASP.NET Core MVC for:

- Creating/editing/deleting script tasks

- Managing input/output variables

- Executing and previewing script results

## Folder Structure
``` bash
ScriptTaskExecuter.Net/
├── ScriptTaskExecutor.Engine/
│   ├── DataTypes/
│   ├── Executors/
│       ├── IScriptTaskExecutor.cs
│       ├── ScriptResultConverter.cs
│       └── ScriptTaskExecutor.cs
│   └── Models/
├── ScriptTaskExecutor.Net/
│   ├── Contexts/
│   ├── Controllers/
│   ├── Helpers/
│   ├── Models/
│       ├── Entities/
│           ├── ScriptTask.cs
│           └── ScriptTaskVariable.cs
│   ├── Services/
│   └── Views/
├── ScriptTaskExecutor.Net.Test/
│   ├── DeepEqualityComparer.cs
│   ├── DictionaryComparer.cs
│   └── ScriptTaskExecutorTest.cs
│   
```

## Getting Started
1. Clone the repo
``` bash
git clone https://github.com/adelehtamaskani/JsScriptTaskExecuter.Net.git
cd ScriptTaskExecuter.Net
```
2. Restore dependencies
``` bash
dotnet restore
```
3. Apply EF Core migrations and run
``` bash
dotnet ef database update
dotnet run --project ScriptTaskExecutor.Net

```
4. Run unit tests
``` bash
dotnet test

```
## Technologies Used
- .NET 8

- Microsoft.ClearScript.V8

- ASP.NET Core MVC

- Entity Framework Core

- xUnit

## Contributions
Feel free to open issues or submit pull requests. Suggestions and improvements are always welcome!