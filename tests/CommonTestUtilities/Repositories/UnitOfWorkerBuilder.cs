using Moq;
using TaskManager.Domain.Repositories;

namespace CommonTestUtilities.Repositories;

public class UnitOfWorkBuilder
{
    public static Mock<IUnitOfWork> Build()
    {
        var mock = new Mock<IUnitOfWork>();

        mock.Setup(u => u.Commit()).Returns(Task.CompletedTask);

        return mock;
    }
}