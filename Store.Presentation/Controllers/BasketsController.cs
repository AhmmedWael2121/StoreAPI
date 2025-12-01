using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Store.Domain.Exceptions.BadRequest.BasketExceptions;
using Store.Domain.Exceptions.NotFound.BasketExceptions;
using Store.Presentation.Attributes;
using Store.Service.Abstractions;
using Store.Shared.DTOs.Baskets;
using Store.Shared.DTOs.ErrorModels;
namespace Store.Presentation.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BasketsController(IServiceManager _serviceManager) : ControllerBase
    {
       

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBasketDto))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorDetails))]

        [Cache(60)]
        public async Task<IActionResult> GetBasketById(string id)
        {
          var getBasket= await  _serviceManager.BasketService.GetBasketAsync(id);
            return Ok(getBasket) ?? throw new BasketNotFoundException(id);
            // Implementation to retrieve basket by id
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CustomerBasketDto))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorDetails))]

        public async Task<IActionResult> CreateOrUpdateBasket(CustomerBasketDto dto)
        {
            var createBasket = await _serviceManager.BasketService.UpdateBasketAsync(dto,TimeSpan.FromDays(1));
             
            return Ok(createBasket) ?? throw new UpdateOrCreateBasketBadRequestException(createBasket.Id) ;
            // Implementation to create a new basket
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]

        public async Task<IActionResult> DeleteBasketById(string id)
        {
            var res = await _serviceManager.BasketService.DeleteBasketAsync(id);
            return Ok(res)?? throw new DeleteBasketBadRequestException();
            // Implementation to delete basket by id
        }



    }
}
