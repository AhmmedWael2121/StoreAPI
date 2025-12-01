using AutoMapper;
using Store.Domain.Entities.Baskets;
using Store.Domain.Exceptions.BadRequest.BasketExceptions;
using Store.Domain.Exceptions.NotFound.BasketExceptions;
using Store.Persistence.Repository;
using Store.Service.Abstractions.Baskets;
using Store.Shared.DTOs.Baskets;
namespace Store.Service.Basket;
public class BasketService(IBasketRepository basketRepository,IMapper mapper) : IBasketService
{
    public async Task<CustomerBasketDto?> GetBasketAsync(string basketId)
    {
       var basketData = await  basketRepository.GetBasketAsync(basketId) ?? throw new BasketNotFoundException(basketId);
        
        var basketDto = mapper.Map<CustomerBasketDto>(basketData) ?? throw new BasketNotFoundException(basketId);
     
        return basketDto;
    }

    public async Task<CustomerBasketDto> UpdateBasketAsync(CustomerBasketDto basketDto, TimeSpan duration)
    {
        var basketData = mapper.Map<CustomerBasket>(basketDto) ?? throw new BasketNotFoundException(basketDto.Id);
       
        var updatedBasket = await basketRepository.UpdateBasketAsync(basketData,duration) ?? throw new BasketNotFoundException(basketDto.Id);
        
        var updatedBasketDto = mapper.Map<CustomerBasketDto>(updatedBasket);
        
        return updatedBasketDto ?? throw new BasketNotFoundException(basketDto.Id);
    }

    public async Task<bool> DeleteBasketAsync(string basketId)
    {
        var basketData = await basketRepository.GetBasketAsync(basketId) ?? throw new BasketNotFoundException(basketId) ;

        var deleted = await basketRepository.DeleteBasketAsync(basketId);
        return deleted ? deleted : throw new DeleteBasketBadRequestException();
    }
}
