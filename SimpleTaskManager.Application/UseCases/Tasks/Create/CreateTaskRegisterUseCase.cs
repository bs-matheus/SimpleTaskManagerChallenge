using FluentValidation;
using SimpleTaskManager.Application.Validators;
using SimpleTaskManager.Communication.Requests;
using SimpleTaskManager.Communication.Responses;
using SimpleTaskManager.Repository.Context;
using SimpleTaskManager.Repository.Models;

namespace SimpleTaskManager.Application.UseCases.Tasks.Create;

public class CreateTaskRegisterUseCase
{
    private readonly TaskRegisterDbContext _dbContext;

    public CreateTaskRegisterUseCase(TaskRegisterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ResponseTaskRegisterJson> ExecuteAsync(RequestCreateTaskRegisterJson request)
    {
        try
        {
            var taskRegister = new TaskRegister
            {
                Name = request.Name,
                Description = request.Description,
                Priority = request.Priority,
                DueDate = request.DueDate,
                Status = Enums.TaskStatus.Pending.ToString()
            };

            var validator = new TaskRegisterValidator();
            validator.ValidateAndThrow(taskRegister);

            var addedTask = _dbContext.Tasks.Add(taskRegister).Entity;
            await _dbContext.SaveChangesAsync();

            var response = new ResponseTaskRegisterJson
            {
                Id = addedTask.Id,
                Name = addedTask.Name,
                Description = addedTask.Description,
                Priority = addedTask.Priority,
                DueDate = addedTask.DueDate,
                Status = addedTask.Status
            };

            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
