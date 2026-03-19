using TaskManager.Domain.Enums;

namespace TaskManager.Communication.Requests;

public class RequestUpdateTaskJson
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
}
