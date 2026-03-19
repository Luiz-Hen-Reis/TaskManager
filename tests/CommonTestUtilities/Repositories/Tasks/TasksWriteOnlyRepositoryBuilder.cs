using Moq;
using TaskManager.Domain.Repositories.Tasks;

namespace CommonTestUtilities.Repositories.Tasks;

public class TasksWriteOnlyRepositoryBuilder
{
    public static Mock<ITasksWriteOnlyRepository> Build()
    {
        var mock = new Mock<ITasksWriteOnlyRepository>();

        mock.Setup(r => r.Add(It.IsAny<TaskManager.Domain.Entities.TaskItem>()))
            .Returns(Task.CompletedTask);

        return mock;
    }
}