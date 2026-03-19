using AutoMapper;
using TaskManager.Application.AutoMapper;

namespace CommonTestUtilities.Mapper;

public class MapperBuilder
{
    public static IMapper Build()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<AutoMapping>();
        });

        return config.CreateMapper();
    }
}