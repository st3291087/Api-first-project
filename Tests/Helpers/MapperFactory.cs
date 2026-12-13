using AutoMapper;
using EF.Mapping;

namespace Tests.Helpers;

/// <summary>Builds the real AutoMapper configuration of the API, so tests exercise the same maps as production.</summary>
public static class MapperFactory
{
    public static IMapper Create()
    {
        MapperConfiguration configuration = new(cfg => cfg.AddProfile<UserMappingProfile>());
        return configuration.CreateMapper();
    }
}
