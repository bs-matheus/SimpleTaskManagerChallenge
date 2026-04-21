using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Application.Exceptions;
using SimpleTaskManager.Communication.Responses;
using SimpleTaskManager.Repository.Context;

namespace SimpleTaskManager.Application.UseCases.Tasks.GetAll;

public class GetAllTasksUseCase
{
    private readonly TaskRegisterDbContext _dbContext;

    public GetAllTasksUseCase(TaskRegisterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ResponseAllTasksJson Execute()
    {
        try
        {
            var tasks = _dbContext.Tasks.AsNoTracking();

            if (!tasks.Any())
            {
                throw new NoTasksFoundException();
            }

            var response = new ResponseAllTasksJson();

            foreach (var task in tasks)
            {
                response.Tasks.Add(new ResponseTaskRegisterBasicJson
                {
                    Id = task.Id,
                    Name = task.Name,
                    Priority = task.Priority,
                    Status = task.Status
                });
            }

            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
