using AutoMapper;
using TaskManager.Communication.Responses;
using TaskManager.Domain.Entities;
namespace TaskManager.Application.AutoMapper;

public class AutoMapping : Profile
{
    public AutoMapping()
    {
        RequestToEntity();
        EntityToResponse();
    }

    private void RequestToEntity()
    {
        
    }

    private void EntityToResponse()
    {
        CreateMap<TaskItem, ResponseShortTaskJson>();
    }
}
