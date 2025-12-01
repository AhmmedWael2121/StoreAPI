using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Store.Domain.Contracts;
using Store.Domain.Entities.Identities;
using Store.Persistence.Repository;
using Store.Service.Abstractions;
using Store.Service.Abstractions.Auth;
using Store.Service.Abstractions.Baskets;
using Store.Service.Abstractions.Cashes;
using Store.Service.Abstractions.Orders;
using Store.Service.Abstractions.Payment;
using Store.Service.Abstractions.Products;
using Store.Service.Auth;
using Store.Service.Basket;
using Store.Service.Cashes;
using Store.Service.Orders;
using Store.Service.Payment;
using Store.Service.Products;
namespace Store.Service
{
    public class ServiceManager: IServiceManager
    {
        public IProductService ProductService { get; }
        public IBasketService BasketService { get; }
        public ICacheService CacheService { get; }
        public IOrderService OrderService { get; }
        public IAuthService AuthService { get; }

        public IPaymentService PaymentService { get; }

        public ServiceManager(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IBasketRepository basketRepository,
            ICacheRepository cacheRepository,
            UserManager<AppUser> userManager,
            IConfiguration configuration
            )
        {
            ProductService = new ProductService(unitOfWork, mapper);
            BasketService = new BasketService(basketRepository, mapper);
            CacheService = new CacheService(cacheRepository);
            OrderService = new OrderService(unitOfWork, mapper, basketRepository);
            PaymentService = new PaymentService(basketRepository, unitOfWork, configuration, mapper);
            // The concrete Auth service class name varies; use the actual implementation in your project.
            AuthService = new Authservice(userManager, mapper);
        }
    }
}
