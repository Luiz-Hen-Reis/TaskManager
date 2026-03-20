using Moq;
using TaskManager.Domain.Repositories.Tasks;

namespace CommonTestUtilities.Repositories.Tasks;

public class TasksWriteOnlyRepositoryBuilder
{
    public static Mock<ITasksWriteOnlyRepository> Build(bool deleteResult = true)
    {
        var mock = new Mock<ITasksWriteOnlyRepository>();

        mock.Setup(r => r.Add(It.IsAny<TaskManager.Domain.Entities.TaskItem>()))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.Delete(It.IsAny<Guid>()))
            .ReturnsAsync(deleteResult);

        return mock;
    }
}