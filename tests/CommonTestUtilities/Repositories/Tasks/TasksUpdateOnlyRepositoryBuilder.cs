using Moq;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Repositories.Tasks;

namespace CommonTestUtilities.Repositories.Tasks;

public class TasksUpdateOnlyRepositoryBuilder
{
    public static Mock<ITasksUpdateOnlyRepository> Build(TaskItem? task = null)
    {
        var mock = new Mock<ITasksUpdateOnlyRepository>();

        mock.Setup(r => r.GetById(It.IsAny<Guid>()))
            .ReturnsAsync(task);

        return mock;
    }
}