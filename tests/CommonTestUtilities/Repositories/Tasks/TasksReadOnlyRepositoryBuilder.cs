using CommonTestUtilities.Entities;
using Moq;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Repositories.Tasks;

namespace CommonTestUtilities.Repositories.Tasks;

public class TasksReadOnlyRepositoryBuilder
{
    public static Mock<ITasksReadOnlyRepository> Build(List<TaskItem>? tasks = null)
    {
        var taskList = tasks ?? TaskItemFactory.Build();
        var mock = new Mock<ITasksReadOnlyRepository>();

        mock.Setup(r => r.GetAllPaged(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<TaskItemStatus?>()))
            .ReturnsAsync(tasks ?? TaskItemFactory.Build());

        mock.Setup(r => r.GetById(It.IsAny<Guid>()))
            .ReturnsAsync(taskList.FirstOrDefault());

        return mock;
    }
}