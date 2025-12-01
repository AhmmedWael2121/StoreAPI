using Store.Shared.DTOs.Orders;
using Store.Shared.DTOs.Orders.DeliveryMethod;
using Store.Shared.DTOs.ProductDto;
namespace Store.Service.Abstractions.Orders
{
    public interface IOrderService
    {
        // BasketId - DeliveryMethodId - UserEmail 
        // authorized user
      public Task<OrderResponse> CreateOrderAsync(OrderRequest request , string userEmail);
     public Task<OrderResponse>? GetOrderByIdAsync(int id ,string userEmail);
        public Task<IEnumerable<OrderResponse>> GetOrdersForUserAsync( string userEmail);
        public Task<IEnumerable<DeliveryMethodResponse>>GetDeliveryMethodsAsync(); 

    }
}
