namespace SimpleTaskManager.Application.Exceptions;

public class NoTasksFoundException : Exception
{
    public NoTasksFoundException() : base(message: "No tasks found")
    {
    }

    public NoTasksFoundException(string? message) : base(message)
    {
    }
}
