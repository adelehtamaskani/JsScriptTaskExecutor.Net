using Microsoft.EntityFrameworkCore;
using ScriptTaskExecutor.Net.Contexts;
using ScriptTaskExecutor.Net.Models.DataTypes;
using ScriptTaskExecutor.Net.Models.Entities;
using ScriptTaskExecutor.Net.Models.ScriptExecutor;
using ScriptTaskExecutor.Net.Results;
using System.Collections.Generic;

namespace ScriptTaskExecutor.Net.Models.Services.ScriptTasks
{
    public class ScriptTasksServices(IDatabaseContext _context, IScriptTaskExecutor _scriptTaskExecutor) : IScriptTasksServices
    {
        public async Task<Result> Add(ScriptTaskDto scriptTaskDto)
        {
            if(await _context.ScriptTasks
                .AnyAsync(x=> x.Name.Trim().ToLower() == scriptTaskDto.Name.Trim().ToLower()))
                return Result.Fail("the scriptTask Name is duplicate", StatusCodes.Status400BadRequest);

            await _context.ScriptTasks.AddAsync(new ScriptTask
            {
                Name = scriptTaskDto.Name,
                Statement = scriptTaskDto.Statement,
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
                var scriptTaskOutputs = _scriptTaskExecutor.ExecuteScript(new ScriptExecutionContext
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
            catch
            {
                return Result<ScriptTaskOutputDto>.Fail($"An error occured on scriptTask execution", StatusCodes.Status500InternalServerError);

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

            scriptTask.ScriptTaskVariables.Clear();
            scriptTask.Name = scriptTaskDto.Name;
            scriptTask.Statement = scriptTaskDto.Statement;
            scriptTask.ScriptTaskVariables = scriptTaskDto.Variables.Select(x => new ScriptTaskVariable
            {
                Name = x.Name,
                DefaultValue = x.DefaultValue,
                Type = x.Type,
                Input = x.Input,
                Output = x.Output,
            }).ToList();
            await _context.SaveChangesAsync();
            return Result.Success("edited successfully");
        }
    }
}
