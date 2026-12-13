using AutoMapper;
using DTO;
using Entity.Models;


namespace EF.Mapping;

public sealed class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserDTOResponse>();

        CreateMap<UserDTORequest, User>();
        CreateMap<Category, CategoryDTO>();

        CreateMap<OrderItem, OrderItemDTO>().ReverseMap();


        CreateMap<Order, OrderResDTO>();
        CreateMap<OrderReqDTO,Order>();

CreateMap<Product, ProductDTO>()
    .ForCtorParam(nameof(ProductDTO.CategoryName),
                  opt => opt.MapFrom(src => src.Category.CategoryName));


    }
}
