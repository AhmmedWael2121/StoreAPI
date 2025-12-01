using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Store.Service.Abstractions;
using Store.Service.Mapper.Auth;
using Store.Service.Mapper.Basket;
using Store.Service.Mapper.OrderMap;
using Store.Service.Mapper.Products;
namespace Store.Service.ServiceExtensions
{
    public static class AppServiceRegistrations
    {
        public static IServiceCollection AddAppService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IServiceManager, ServiceManager>();
            services.AddAutoMapper(m => m.AddProfile(new ProductProfile(configuration)));
            services.AddAutoMapper(m => m.AddProfile(new BasketProfile()));
            services.AddAutoMapper(m => m.AddProfile(new OrderProfile()));
            services.AddAutoMapper(m => m.AddProfile(new AuthProfile()));
            return services;

        }
    }
}
