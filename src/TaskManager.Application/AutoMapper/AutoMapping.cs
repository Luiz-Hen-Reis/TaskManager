using AutoMapper;
using TaskManager.Communication.Requests;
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
        CreateMap<RequestRegisterTaskJson, TaskItem>();
    }

    private void EntityToResponse()
    {
        CreateMap<TaskItem, ResponseShortTaskJson>();
        CreateMap<TaskItem, ResponseTaskJson>();
    }
}
