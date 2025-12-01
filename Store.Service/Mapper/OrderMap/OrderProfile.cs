using AutoMapper;
using Store.Domain.Entities.Orders;
using Store.Shared.DTOs.Orders;
using Store.Shared.DTOs.Orders.DeliveryMethod;
namespace Store.Service.Mapper.OrderMap
{
    public class OrderProfile : Profile

    {
        public OrderProfile()
        {
            CreateMap<OrderAddressDto, OrderAddresses>()
                .ReverseMap();
         
            CreateMap<Order, OrderResponse>()
                .ForMember(o => o.DeliveryMethod, o => o.MapFrom(o => o.DeliveryMethod.ShortName))
                .ForMember(o => o.Total, o => o.MapFrom(o => o.GetTotal()))
                .ReverseMap();

            CreateMap<OrderItem,OrderItemDto>()
                .ForMember(o=>o.ProductName , o=>o.MapFrom(o=>o.Product.ProductName))
                .ForMember(o=>o.ProductId, o=>o.MapFrom(o=>o.Product.ProductItemId))
                .ForMember(o=>o.PictureUrl , o=>o.MapFrom(o=>o.Product.PictureUrl))
                .ReverseMap();

            CreateMap<DeliveryMethod,DeliveryMethodResponse>().ReverseMap();
        }
    }
}
