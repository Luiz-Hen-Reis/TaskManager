using TaskManager.Domain.Enums;

namespace TaskManager.Communication.Responses;

public class ResponseShortTaskJson
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
