
# JsScriptTaskExecuter.Net

**JsScriptTaskExecuter.Net** is a .NET-based JavaScript task execution engine powered by Microsoft ClearScript V8. It features a decoupled architecture with a reusable execution engine (ScriptTaskExecutor.Engine) and an MVC web application for full CRUD support. It supports safe script execution with input/output variable handling, library injection, timeout control, and dynamic script management.
It is particularly useful for executing script tasks in BPMN or workflow engines where dynamic logic is required. It also supports user-defined business rules, allowing domain experts to manage and update logic without modifying application code. This makes it valuable for scenarios where business logic needs to be externally configurable or frequently updated.
Additionally, it can be used to script behaviors in games or simulation engines by enabling runtime customization of entity behavior—for example, adding behavior to game objects via scripts (e.g., NPC logic).

---

## Features

- Execute JavaScript using the V8 engine (via Microsoft ClearScript)
- Strongly-typed input/output variable handling (primitive, object, list types)
- Inject reusable JavaScript libraries at runtime
- Timeout control to safely prevent long-running or stuck scripts
- Type-safe conversions between script and .NET types
- Fully unit-tested core engine (xUnit)
- ASP.NET Core MVC interface for script task CRUD and live execution
- Modular, decoupled architecture (separate execution engine + UI project)

---

## Project Structure & Core Components
The core logic of this project resides in the `ScriptTaskExecutor.Engine` class library, specifically within the `Executors/ScriptTaskExecutor.cs` file. This class is responsible for safely executing JavaScript code using the V8 engine, handling input/output variables, injecting reusable libraries, and enforcing execution timeouts.

### Key Components:
- `ScriptTaskExecutor.Engine`: Contains the execution engine and core logic for scripting.
- `ScriptTaskExecutor.Net`: ASP.NET Core MVC application providing a UI and backend for managing and executing script tasks.
- `ScriptTaskExecutor.Net.Test`: Unit test project verifying engine functionality, variable handling, and timeout behavior.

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

## How It Works
The ScriptTaskExecutor class executes JavaScript scripts with support for:

- Initializing input variables (primitive, object, list)

- Loading JS libraries before execution

- Running the script with timeout

- Extracting and validating output variables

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
- Number (supports .NET numeric types like `Int32`, `Int64`, `Double`, etc.)
- Boolean
- Object
- List

Use helper methods like `DataTypeHelper.GetSystemType()` and `ScriptResultConverter.ToNativeObject()` to ensure correct type conversion between enum values and .NET system types.


**Script Execution Method**
```csharp
public Task<Dictionary<string, object?>> ExecuteScript(ScriptExecutionContext context)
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
var result = await executor.ExecuteScript(context);

Console.WriteLine(result["sum"]); // Output: 30
```

## MVC Interface
Web-based UI built with ASP.NET Core MVC for:

- Creating/editing/deleting script tasks

- Managing input/output variables

- Executing and previewing script results

## Unit Testing
The project includes unit tests using **xUnit** for:

- Input/output mapping

- Type validation

- Timeout enforcement

- Script and library execution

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
