namespace SimpleTaskManager.Communication.Requests;

public class RequestCreateTaskRegisterJson
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
}
