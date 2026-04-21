using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Application.Exceptions;
using SimpleTaskManager.Application.Validators;
using SimpleTaskManager.Communication.Requests;
using SimpleTaskManager.Communication.Responses;
using SimpleTaskManager.Repository.Context;

namespace SimpleTaskManager.Application.UseCases.Tasks.Update;

public class UpdateTaskRegisterUseCase
{
    private readonly TaskRegisterDbContext _dbContext;

    public UpdateTaskRegisterUseCase(TaskRegisterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ResponseTaskRegisterJson> ExecuteAsync(Guid id, RequestUpdateTaskRegisterJson request)
    {
        try
        {
            var tasks = _dbContext.Tasks.AsNoTracking();

            var targetTask = tasks.FirstOrDefault(t => t.Id == id);
            if (targetTask is null)
            {
                throw new NoTasksFoundException(message: $"No task found to update with ID {id}");
            }

            targetTask.Name = request.Name;
            targetTask.Description = request.Description;
            targetTask.Priority = request.Priority;
            targetTask.DueDate = request.DueDate;
            targetTask.Status = request.Status;

            var validator = new TaskRegisterValidator();
            validator.ValidateAndThrow(targetTask);

            var updatedTask = _dbContext.Tasks.Update(targetTask).Entity;
            await _dbContext.SaveChangesAsync();

            var response = new ResponseTaskRegisterJson
            {
                Id = updatedTask.Id,
                Name = updatedTask.Name,
                Description = updatedTask.Description,
                Priority = updatedTask.Priority,
                DueDate = updatedTask.DueDate,
                Status = updatedTask.Status
            };

            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
