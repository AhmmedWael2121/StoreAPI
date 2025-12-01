using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Store.Presentation.Attributes;
using Store.Service.Abstractions;
using Store.Shared.DTOs;
using Store.Shared.DTOs.ErrorModels;
using Store.Shared.DTOs.ProductDto;
namespace Store.Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductsController(IServiceManager _serviceManager) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK,Type = typeof(PaginationResponse<ProductResponse>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError,Type = typeof(ErrorDetails))]
    [ProducesResponseType(StatusCodes.Status400BadRequest,Type = typeof(ErrorDetails))]
    [Cache(60)]
    public async Task<ActionResult<ProductResponse>> GetProducts([FromQuery] ProductQueryParams productQuery)
    {
        var products = await _serviceManager.ProductService.GetAllProductAsync(productQuery);
        return Ok(products);
    }

    [HttpGet("{Id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PaginationResponse<ProductResponse>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorDetails))]
    [Cache(120)]
    public async Task<IActionResult> GetProductById(int? Id)
    {
        if (Id == null) BadRequest();

        var product = await _serviceManager.ProductService.GetProductById(Id.Value);
        return Ok(product);

    }

    [HttpGet("Brands")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PaginationResponse<BrandTypeResponse>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
    [Cache(3600)]
    public async Task<IActionResult> GetAllBrands()
    {
        var res = await _serviceManager.ProductService.GetAllBrandAsync();
        return Ok(res);
    }

    [HttpGet("Types")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PaginationResponse<BrandTypeResponse>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
    [Cache(3600)]
    public async Task<IActionResult> GetAllTypes()
    {
        var res = await _serviceManager.ProductService.GetAllTypeAsync();
        return Ok(res);
    }
}