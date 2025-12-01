using AutoMapper;
using Store.Domain.Entities.Identities;
using Store.Shared.DTOs.AuthModels;
namespace Store.Service.Mapper.Auth
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<Address,AddressDto>().ReverseMap();
        }
    }
}
