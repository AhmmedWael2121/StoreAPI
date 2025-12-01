using Store.Service.Abstractions.Auth;
using Store.Service.Abstractions.Baskets;
using Store.Service.Abstractions.Cashes;
using Store.Service.Abstractions.Orders;
using Store.Service.Abstractions.Payment;
using Store.Service.Abstractions.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstractions
{
    public interface IServiceManager
    {
        IProductService ProductService { get; }
        IBasketService BasketService { get; }
        ICacheService CacheService { get; }
        IAuthService AuthService { get; }
        IOrderService OrderService { get; }
        IPaymentService PaymentService { get; }
    }
}
