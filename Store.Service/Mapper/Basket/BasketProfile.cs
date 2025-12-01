using AutoMapper;
using Store.Domain.Entities.Baskets;
using Store.Shared.DTOs.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Mapper.Basket
{
    public class BasketProfile :Profile
    {
        public BasketProfile()
        {
            // Mapping configuration from CustomerBasket to CustomerBasketDto
            CreateMap<CustomerBasket, CustomerBasketDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items)).ReverseMap();
            // Mapping configuration from BasketItem to BasketItemDto
            CreateMap<BasketItem, BasketItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity)).ReverseMap();

        }
    }
}
