using Bogus;
using TaskManager.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestRegisterTaskJsonBuilder
{

    public static RequestRegisterTaskJson Build()
    {
        return new Faker<RequestRegisterTaskJson>()
            .RuleFor(r => r.Title, faker => faker.Lorem.Sentence())
            .RuleFor(r => r.Description, faker => faker.Lorem.Paragraph())
            .Generate();
    }

}
