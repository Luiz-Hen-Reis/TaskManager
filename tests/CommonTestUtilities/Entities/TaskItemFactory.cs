using Bogus;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace CommonTestUtilities.Entities;

public class TaskItemFactory
{
    public static List<TaskItem> Build(int count = 10)
    {
        return new Faker<TaskItem>()
            .RuleFor(t => t.Id, _ => Guid.NewGuid())
            .RuleFor(t => t.Title, f => f.Lorem.Sentence())
            .RuleFor(t => t.Description, f => f.Lorem.Paragraph())
            .RuleFor(t => t.Status, f => f.PickRandom<TaskItemStatus>())
            .RuleFor(t => t.CreatedAt, f => f.Date.Past())
            .RuleFor(t => t.UpdatedAt, f => f.Date.Recent())
            .Generate(count);
    }
}