using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Application.Exceptions;
using SimpleTaskManager.Repository.Context;

namespace SimpleTaskManager.Application.UseCases.Tasks.Delete;

public class DeleteTaskRegisterUseCase
{
    private readonly TaskRegisterDbContext _dbContext;

    public DeleteTaskRegisterUseCase(TaskRegisterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ExecuteAsync(Guid id)
    {
        try
        {
            var tasks = _dbContext.Tasks.AsNoTracking();

            var targetTask = tasks.FirstOrDefault(t => t.Id == id);
            if (targetTask is null)
            {
                throw new NoTasksFoundException(message: $"No task found to delete with ID {id}");
            }

            _dbContext.Tasks.Remove(targetTask);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }
}
