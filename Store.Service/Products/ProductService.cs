using AutoMapper;
using Store.Domain.Contracts;
using Store.Domain.Entities.Products;
using Store.Domain.Exceptions.BadRequest.ProductExceptions;
using Store.Domain.Exceptions.NotFound.ProductExceptions;
using Store.Service.Abstractions.Products;
using Store.Service.Specifications.Products;
using Store.Shared.DTOs;
using Store.Shared.DTOs.ProductDto;
namespace Store.Service.Products;
public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
{
    public async Task<PaginationResponse<ProductResponse>> GetAllProductAsync(ProductQueryParams productQuery)
    {
        //var spec = new BaseSpecification<int , Product >( null ) ;
        //spec.IncludesExp.Add(p => p.Brand)   ;
        //spec.IncludesExp.Add(p => p.Type)    ;

        var spec = new ProductWithBrandAndTypeSpecification(productQuery);
        var products = await _unitOfWork.GetRepository<int, Product>().GetAllAsync(spec)?? throw new ProductBadRequestException()  ;
        var res = _mapper.Map<IEnumerable<ProductResponse>>(products) ?? throw new ProductBadRequestException();
        return new PaginationResponse<ProductResponse>(
            pageNumber: productQuery.PageNumber,pageSize: productQuery.PageSize,0,res
            ) ?? throw new ProductBadRequestException();
    }
    public async Task<ProductResponse> GetProductById(int id)
    {
        var spec = new ProductWithBrandAndTypeSpecification(id);
        var products = await _unitOfWork.GetRepository<int, Product>().GetAsync(spec) ?? throw new ProductNotFoundException(id);
        var res = _mapper.Map<ProductResponse>(products) ?? throw new ProductBadRequestException();

        return res;

    }
    public async Task<IEnumerable<BrandTypeResponse>> GetAllBrandAsync()
    {
        var brands = await _unitOfWork.GetRepository<int, ProductBrand>().GetAllAsync() ?? throw new BrandBadRequestException();
        var res = _mapper.Map<IEnumerable<BrandTypeResponse>>(brands) ?? throw new BrandBadRequestException();
        return res;
    }
    public async Task<IEnumerable<BrandTypeResponse>> GetAllTypeAsync()
    {
        var products = await _unitOfWork.GetRepository<int, ProductType>().GetAllAsync() ?? throw new TypeBadRequestException();
        var res = _mapper.Map<IEnumerable<BrandTypeResponse>>(products) ?? throw new TypeBadRequestException();
        return res;
    }

}
