using System.Runtime.Serialization;

namespace TaskManager.Domain.Enums;

public enum TaskItemStatusFilter
{
    [EnumMember(Value = "pending")]
    PENDING = 0,

    [EnumMember(Value = "in_progress")]
    IN_PROGRESS = 1,

    [EnumMember(Value = "done")]
    DONE = 2
}
