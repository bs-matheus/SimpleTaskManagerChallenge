using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Application.Exceptions;
using SimpleTaskManager.Communication.Responses;
using SimpleTaskManager.Repository.Context;

namespace SimpleTaskManager.Application.UseCases.Tasks.GetById;

public class GetTaskByIdUseCase
{
    private readonly TaskRegisterDbContext _dbContext;

    public GetTaskByIdUseCase(TaskRegisterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ResponseTaskRegisterJson Execute(Guid id)
    {
        try
        {
            var tasks = _dbContext.Tasks.AsNoTracking();

            var targetTask = tasks.FirstOrDefault(t => t.Id == id);
            if (targetTask is null)
            {
                throw new NoTasksFoundException(message: $"No task found with ID {id}");
            }

            var response = new ResponseTaskRegisterJson
            {
                Id = id,
                Name = targetTask.Name,
                Description = targetTask.Description,
                Priority = targetTask.Priority,
                DueDate = targetTask.DueDate,
                Status = targetTask.Status
            };

            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
