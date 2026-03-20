using AutoMapper;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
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
        CreateMap<RequestUpdateTaskJson, TaskItem>()
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember is not null));

    }

    private void EntityToResponse()
    {
        CreateMap<TaskItem, ResponseShortTaskJson>();
        CreateMap<TaskItem, ResponseTaskJson>();
    }
}
