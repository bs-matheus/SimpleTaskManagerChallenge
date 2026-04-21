namespace SimpleTaskManager.Communication.Responses;

public class ResponseTaskRegisterBasicJson
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
