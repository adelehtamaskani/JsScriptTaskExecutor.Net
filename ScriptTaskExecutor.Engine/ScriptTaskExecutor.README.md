# JsScriptTaskExecutor.Net

A .NET library powered by the **Microsoft ClearScript V8** engine to safely execute JavaScript scripts, with strongly-typed inputs/outputs, timeout control, and dynamic library injection. It is particularly useful for executing **script tasks in BPMN or workflow engines** where dynamic logic is required.

## Features

- Execute JavaScript using Microsoft ClearScript V8 engine (cross-platform: `win-x64`, `linux-x64`, `osx-x64`, `osx-arm64`)
- Strongly-typed input/output variable handling (primitives, objects, lists) **plus schema-less `Dynamic` mode** (`DataTypesEnum.Dynamic`, `DynamicInputs`, `DynamicOutputs`)
- Inject reusable JavaScript libraries at runtime with **in-memory timestamp-invalidated caching**, path traversal guard, extension allowlist, and file size limits
- Interrupt-based timeout & `CancellationToken` support (`V8ScriptEngine.Interrupt`) to immediately terminate infinite loops or canceled scripts
- Configurable V8 heap and stack limits (`MaxHeapSizeMb`, `MaxYoungSpaceSizeMb`, `MaxStackUsageBytes`) to protect the host process from OOM and stack overflows
- Safe range-checked numeric narrowing conversions and named floating-point JSON serialization (`NaN`, `Infinity`)

## Security & Sandboxing

`JsScriptTaskExecutor` enforces per-execution isolation boundaries inside the host process:

- **Real Timeout & Cancellation:** Exceeding `TimeoutMs` or triggering a `CancellationToken` calls `V8ScriptEngine.Interrupt()` to abort runaway scripts immediately.
- **Memory & Stack Limits:** `ScriptTaskSettings` configures `MaxHeapSizeMb` (default `64 MB`), `MaxYoungSpaceSizeMb` (default `16 MB`), and `MaxStackUsageBytes` (default `512 KB`).
- **Library Path Traversal Guard & Caching:** Library paths are normalized with `Path.GetFullPath` and restricted to `LibrariesPath`, blocking `../` escapes and rooted paths. Validated library sources are cached in memory (`ConcurrentDictionary`) and automatically reloaded when `LastWriteTimeUtc` changes on disk.
- **Fresh Isolate Per Execution:** Each execution uses a dedicated, disposed `V8ScriptEngine` with no default access to .NET types, filesystem, or network.
- **Host Responsibility:** Per-request quotas and rate limiting (such as maximum scripts or library count per user) are left to the host application.

## Installation

Install via NuGet:

```bash
dotnet add package JsScriptTaskExecutor.Net
```
Or using the NuGet Package Manager:

```bash
PM> Install-Package JsScriptTaskExecutor.Net
```

## 🛠 Quick Start (Package Usage)
1. Register the service in your Program.cs:

```csharp
using ScriptTaskExecutor.Engine;

var builder = WebApplication.CreateBuilder(args);

// REQUIRED for Console apps: register logging before adding the script executor
builder.Services.AddLogging();

// Configure ScriptTaskExecutor with path to JS libraries and optional sandbox settings
builder.Services.AddScriptTaskExecutor(
    librariesPath: "path/to/your/js/libraries",
    configureSettings: settings =>
    {
        settings.MaxHeapSizeMb = 64;
        settings.MaxStackUsageBytes = 512 * 1024;
    });

var app = builder.Build();
```

This sets up the IScriptTaskExecutor service for injection into controllers or other services.

2. Basic Usage Example

```csharp
using ScriptTaskExecutor.Engine.DataTypes;
using ScriptTaskExecutor.Engine.Executors;
using ScriptTaskExecutor.Engine.Models;

public class ScriptService
{
    private readonly IScriptTaskExecutor _executor;

    public ScriptService(IScriptTaskExecutor executor)
    {
        _executor = executor;
    }

    public async Task RunScript()
    {
        var context = new ScriptExecutionContext
        {
            Script = "result = input1 + input2;",
            Inputs = new Dictionary<string, (DataTypesEnum Type, object? DefaultValue)>
            {
                { "input1", (DataTypesEnum.Int32, 5) },
                { "input2", (DataTypesEnum.Int32, 10) }
            },
            Outputs = new Dictionary<string, DataTypesEnum>
            {
                { "result", DataTypesEnum.Int32 }
            },
            TimeoutMs = 5000
        };

        var outputs = await _executor.ExecuteScript(context);
        Console.WriteLine($"Result: {outputs["result"]}"); // Output: 15
    }
}
```

3. Schema-less (`Dynamic`) Usage Example

Use `DynamicInputs` / `DynamicOutputs` (or `DataTypesEnum.Dynamic`) when variable schemas are not known ahead of time:

```csharp
var context = new ScriptExecutionContext
{
    Script = @"
        var summary = { user: profile.name, total: items.reduce((a, b) => a + b, 0) };
        var doubled = items.map(x => x * 2);
    ",
    DynamicInputs = new Dictionary<string, object?>
    {
        { "profile", new { name = "Alice" } },
        { "items", new[] { 1, 2, 3 } }
    },
    DynamicOutputs = new List<string> { "summary", "doubled" },
    TimeoutMs = 1000
};

var outputs = await _executor.ExecuteScript(context, cancellationToken);
// outputs["summary"] -> Dictionary<string, object?>
// outputs["doubled"] -> List<object?>
```

> **Note (`Dynamic` vs `Object`):** `DataTypesEnum.Object` maps JS objects to `ExpandoObject` and JS arrays to `Dictionary<string, object?>`, whereas `DataTypesEnum.Dynamic` automatically maps JS arrays to `List<object?>`, JS objects to `Dictionary<string, object?>`, and primitives directly to native .NET types without strict type checks.

## ⚠️ Important — Declaring Output Variables in JavaScript
Any JavaScript variable you expect to retrieve as an **output variable** must be declared with `var`.

In JavaScript, `let` and `const` are **block-scoped** and are **not** attached to the global object,
so they will not be accessible from the .NET side after script execution.

### Why this is required

When the V8 engine executes your script, only variables declared with `var` at the top level are added as properties
of the global object. Variables declared with `let` or `const` live in the script’s internal scope and are not visible outside the script.

### ✅ Example (works)
```javascript
var result = inputValue * 2;
```
### ❌ Example (will not work)
```javascript
let result = inputValue * 2;
const result = inputValue * 2;

```
### 💡 If you must use `let` or `const`
Explicitly assign the value to the global object:
```javascript
let result = inputValue * 2;
globalThis.result = result; // Now accessible from C#

```
