namespace SimpleTaskManager.Communication.Responses;

public class ResponseAllTasksJson
{
    public List<ResponseTaskRegisterBasicJson> Tasks { get; set; } = [];
}
