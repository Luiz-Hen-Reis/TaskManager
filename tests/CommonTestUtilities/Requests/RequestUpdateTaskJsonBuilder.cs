using Bogus;
using TaskManager.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestUpdateTaskJsonBuilder
{
    public static RequestUpdateTaskJson Build()
    {
        return new Faker<RequestUpdateTaskJson>()
            .RuleFor(r => r.Title, f => f.Lorem.Sentence())
            .RuleFor(r => r.Description, f => f.Lorem.Paragraph())
            .Generate();
    }
}