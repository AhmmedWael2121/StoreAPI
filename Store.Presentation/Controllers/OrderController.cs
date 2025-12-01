using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Service.Abstractions;
using Store.Shared.DTOs.Orders;
using System.Security.Claims;
namespace Store.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IServiceManager _serviceManager ) :ControllerBase
    {
        private string GetUSerEmail() => User.FindFirst(ClaimTypes.Email).Value ;
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(OrderRequest orderRequest)
        {
            try
            {
                var getUser = GetUSerEmail() ?? throw new Exception(); 
            var CreateOrder = await _serviceManager.OrderService.CreateOrderAsync(orderRequest, getUser);
            return Ok(CreateOrder);

            }catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders() => Ok(await _serviceManager.OrderService.GetDeliveryMethodsAsync());
        public async Task<IActionResult> GetAllOrderById(int Id,string UserEmail)
        {
            try
            {
                if (UserEmail != GetUSerEmail())throw new Exception();
                return Ok(await _serviceManager.OrderService.GetOrderByIdAsync(Id,UserEmail));


            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        } 
        public async Task<IActionResult> GetOrdersForUser(string UserEmail)
        {
            try
            {
                if (UserEmail != GetUSerEmail())throw new Exception();
                return Ok(await _serviceManager.OrderService.GetOrdersForUserAsync(UserEmail));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        } 

    }
}
