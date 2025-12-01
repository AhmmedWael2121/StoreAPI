using Store.Shared.DTOs.Baskets;

namespace Store.Service.Abstractions.Baskets
{
    public interface IBasketService
    {
        public Task<CustomerBasketDto?> GetBasketAsync(string basketId);
        public Task<CustomerBasketDto> UpdateBasketAsync(CustomerBasketDto basketDto, TimeSpan duration);
        public Task<bool> DeleteBasketAsync(string basketId);
    }
}
