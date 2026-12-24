using Microsoft.ClearScript;
using Microsoft.EntityFrameworkCore;
using ScriptTaskExecutor.Engine.DataTypes;
using ScriptTaskExecutor.Engine.Executors;
using ScriptTaskExecutor.Engine.Models;
using ScriptTaskExecutor.Net.Contexts;
using ScriptTaskExecutor.Net.Helpers.Results;
using ScriptTaskExecutor.Net.Models.Entities;

namespace ScriptTaskExecutor.Net.Services.ScriptTasks
{
    public class ScriptTasksServices(
        IDatabaseContext _context,
        IScriptTaskExecutor _scriptTaskExecutor,
        ScriptTaskSettingsDto settings,
        IHostEnvironment _environment,
        ILogger<ScriptTasksServices> _logger) : IScriptTasksServices
    {
        private readonly string _libraryFolderPath = settings.LibrariesPath;
        public async Task<Result> Add(ScriptTaskDto scriptTaskDto)
        {
            if(await _context.ScriptTasks
                .AnyAsync(x=> x.Name.Trim().ToLower() == scriptTaskDto.Name.Trim().ToLower()))
                return Result.Fail("the scriptTask Name is duplicate", StatusCodes.Status400BadRequest);

            await _context.ScriptTasks.AddAsync(new ScriptTask
            {
                Name = scriptTaskDto.Name,
                Statement = scriptTaskDto.Statement,
                Libraries = scriptTaskDto.Libraries,
                ScriptTaskVariables = scriptTaskDto.Variables.Select(x=> new ScriptTaskVariable
                {
                    Name = x.Name,
                    DefaultValue = x.DefaultValue,
                    Type = x.Type,
                    Input = x.Input,
                    Output = x.Output,
                }).ToList(),
            });
            await _context.SaveChangesAsync();
            return Result.Success("created successfully");
        }

        public async Task<Result> Delete(int id)
        {
            var scriptTask = await _context.ScriptTasks.FirstOrDefaultAsync(x => x.Id == id);
            if (scriptTask is null) return Result.Fail("the scriptTask not found", StatusCodes.Status404NotFound);
            _context.ScriptTasks.Remove(scriptTask);
            await _context.SaveChangesAsync();

            // Remove library files from the Libraries folder
            if (scriptTask.Libraries != null && scriptTask.Libraries.Any())
            {
                DeleteLibraryFiles(scriptTask.Libraries);
            }

            return Result.Success("deleted successfully");
        }

        public async Task<Result<ScriptTaskOutputDto>> Execute(int id, List<InputVarValueDto> inputVariables)
        {
            var scriptTask = await _context.ScriptTasks
                .Include(x=> x.ScriptTaskVariables)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (scriptTask is null) return Result<ScriptTaskOutputDto>.Fail("the scriptTask not found", StatusCodes.Status404NotFound);

            var scriptTaskInputVars = scriptTask.ScriptTaskVariables.Where(x => x.Input).ToList();
            foreach (var item in inputVariables)
            {
                if(!scriptTaskInputVars.Any(x=> x.Id == item.Id))
                    return Result<ScriptTaskOutputDto>.Fail($"input variable with id = {item.Id} not found for the scriptTask", StatusCodes.Status404NotFound);

            }

            var inputExecVariables = scriptTask.ScriptTaskVariables.Where(x=> x.Input)
                .Select(x => new ExecVariableDto
                {
                    Name = x.Name,
                    Type = x.Type,
                    Value = inputVariables.FirstOrDefault(v=> v.Id == x.Id)?.Value ?? x.DefaultValue,
                }).ToList();

            var outputExecVariables = scriptTask.ScriptTaskVariables.Where(x => x.Output)
                .Select(x => new ExecVariableDto
                {
                    Name = x.Name,
                    Type = x.Type,
                }).ToList();

            try
            {
                var scriptTaskOutputs = await _scriptTaskExecutor.ExecuteScript(new ScriptExecutionContext
                {
                    Script = scriptTask.Statement,
                    Inputs = inputExecVariables.ToDictionary(
                        v => v.Name,
                        v => (v.Type, DataTypeHelper.ConvertToType(v.Value, v.Type))
                    ),
                    Outputs = outputExecVariables.ToDictionary(
                        v => v.Name,
                        v => v.Type
                    ),
                    Libraries = scriptTask.Libraries,
                });
                var scriptTaskDto = new ScriptTaskDto
                {
                    Id = id,
                    Name = scriptTask.Name,
                    Statement = scriptTask.Statement,
                    Variables = scriptTask.ScriptTaskVariables.Select(x => new VariableDto
                    {
                        Id = x.Id,
                        Input = x.Input,
                        Output = x.Output,
                        Name = x.Name,
                        DefaultValue = x.DefaultValue,
                        Type = x.Type,
                    }).ToList(),
                };

                return Result<ScriptTaskOutputDto>.Success(new ScriptTaskOutputDto
                {
                    ScriptTask = scriptTaskDto,
                    InputValues = inputVariables,
                    OutputVariables = scriptTaskOutputs.Select(kvp => new ExecVariableDto
                    {
                        Name = kvp.Key,
                        Type = outputExecVariables.FirstOrDefault(v=> v.Name == kvp.Key).Type,
                        Value = DataTypeHelper.SerializeValue(outputExecVariables.FirstOrDefault(v => v.Name == kvp.Key).Type, kvp.Value),
                    }).ToList(),
                });
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "ScriptTask {ScriptTaskId} timed out or was canceled.", id);
                return Result<ScriptTaskOutputDto>.Fail(ex.Message, StatusCodes.Status408RequestTimeout);
            }
            catch (ScriptEngineException ex)
            {
                _logger.LogWarning(ex, "JavaScript error during ScriptTask {ScriptTaskId} execution.", id);
                return Result<ScriptTaskOutputDto>.Fail($"Script error: {ex.Message}", StatusCodes.Status400BadRequest);
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException or NotSupportedException or InvalidOperationException)
            {
                _logger.LogWarning(ex, "Invalid input or configuration for ScriptTask {ScriptTaskId}.", id);
                return Result<ScriptTaskOutputDto>.Fail(ex.Message, StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during ScriptTask {ScriptTaskId} execution.", id);

                // Expose safe script validation messages (e.g. Type mismatch / OutputVariable) while hiding internal errors in production.
                var isSafeScriptValidation =
                    ex.Message.StartsWith("Type mismatch", StringComparison.Ordinal) ||
                    ex.Message.StartsWith("OutputVariable", StringComparison.Ordinal);

                var message = _environment.IsDevelopment() || isSafeScriptValidation
                    ? ex.Message
                    : "An error occurred during script task execution.";

                return Result<ScriptTaskOutputDto>.Fail(message, StatusCodes.Status500InternalServerError);
            }

        }

        public async Task<Result<ScriptTaskDto>> Get(int id)
        {
            var scriptTask = await _context.ScriptTasks
                .Include(x => x.ScriptTaskVariables)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (scriptTask is null) return Result<ScriptTaskDto>.Fail("the scriptTask not found", StatusCodes.Status404NotFound);

            var scriptTaskDto = new ScriptTaskDto
            {
                Id = id,
                Name = scriptTask.Name,
                Statement = scriptTask.Statement,
                Libraries = scriptTask.Libraries,
                Variables = scriptTask.ScriptTaskVariables.Select(x=> new VariableDto
                {
                    Id = x.Id,
                    Input = x.Input,
                    Output = x.Output,
                    Name = x.Name,
                    DefaultValue = x.DefaultValue,
                    Type = x.Type,
                }).ToList(),
            };
            return Result<ScriptTaskDto>.Success(scriptTaskDto);
        }

        public async Task<Result<List<ScriptTaskDto>>> GetAll()
        {
            var scriptTasks = await _context.ScriptTasks.Include(x=> x.ScriptTaskVariables)
                .Select(x=> new ScriptTaskDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Statement = x.Statement,
                    Libraries = x.Libraries,
                    Variables = x.ScriptTaskVariables.Select(v => new VariableDto
                    {
                        Id = x.Id,
                        Input = v.Input,
                        Output = v.Output,
                        Name = v.Name,
                        DefaultValue = v.DefaultValue,
                        Type = v.Type,
                    }).ToList(),
                })
                .ToListAsync();
            return Result<List<ScriptTaskDto>>.Success(scriptTasks);
        }

        public async Task<Result> Update(ScriptTaskDto scriptTaskDto)
        {
            var scriptTask = await _context.ScriptTasks
                .Include(x=> x.ScriptTaskVariables)
                .FirstOrDefaultAsync(x=> x.Id  == scriptTaskDto.Id);
            if (scriptTask is null) return Result.Fail("the scriptTask not found", StatusCodes.Status404NotFound);

            if (await _context.ScriptTasks
                .AnyAsync(x => x.Id != scriptTask.Id && x.Name.Trim().ToLower() == scriptTaskDto.Name.Trim().ToLower()))
                return Result.Fail("the scriptTask Name is duplicate", StatusCodes.Status400BadRequest);

            var deletedLibraries = scriptTask.Libraries?
                .Where(x => scriptTaskDto.Libraries != null && !scriptTaskDto.Libraries.Contains(x))
                .ToList();

            scriptTask.ScriptTaskVariables.Clear();
            scriptTask.Name = scriptTaskDto.Name;
            scriptTask.Statement = scriptTaskDto.Statement;
            scriptTask.Libraries = scriptTaskDto.Libraries;
            scriptTask.ScriptTaskVariables = scriptTaskDto.Variables.Select(x => new ScriptTaskVariable
            {
                Name = x.Name,
                DefaultValue = x.DefaultValue,
                Type = x.Type,
                Input = x.Input,
                Output = x.Output,
            }).ToList();

            await _context.SaveChangesAsync();

            // Remove deleted files from the Libraries folder
            if (deletedLibraries != null && deletedLibraries.Any())
            {
                DeleteLibraryFiles(deletedLibraries);
            }

            return Result.Success("edited successfully");
        }

        private void DeleteLibraryFiles(List<string> deletedLibraries)
        {
            foreach (var deletedLib in deletedLibraries)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), _libraryFolderPath, deletedLib);
                if (File.Exists(path))
                    File.Delete(path);
            }
        }
    }
}
