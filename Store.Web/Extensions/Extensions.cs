using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Store.Domain.Contracts;
using Store.Domain.Entities.Identities;
using Store.Persistence.Identity.Context;
using Store.Persistence.persistenceExtensions;
using Store.Service.ServiceExtensions;
using Store.Service.Token;
using Store.Shared.DTOs.ErrorModels;
using Store.Shared.JwtOption;
using Store.Web.MiddleWare;
using System.Threading.Tasks;
namespace Store.Web.Extensions
{
    public static class Extensions
    {
        #region Service

        public static IServiceCollection AddAllServices(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddInfrastructureService(configuration);
            services.AddAppService(configuration);
            services.AddWebServices();
            services.AddIdentityServices();
            services.ConfigureApiBehaviorOptions();
            services.Configure<JwtTokenOptions>(configuration.GetSection("jwtOptions"));
            services.AddJwtAuthBarear(configuration);

            services.AddCors(op =>
            {
                op.AddPolicy("AllowAll", op =>
                {
                    op.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin();
                });
            });

            return services;

        }

        private static IServiceCollection ConfigureApiBehaviorOptions(this IServiceCollection services)
        {
            // update validation problem details behavior
            // to return custom validation error response
            services.Configure<ApiBehaviorOptions>(options =>
            {
                // customize the validation error response
                options.InvalidModelStateResponseFactory = (ActionContext) =>
                {
                    // create a custom validation error response
                    var errors = ActionContext.ModelState
                        .Where(e => e.Value.Errors.Any())
                        // project the errors into a list of ValidationError objects
                        .Select(e => new ValidationError
                        {
                            Field = e.Key,
                            Error = e.Value.Errors.Select(er => er.ErrorMessage)
                        }).ToList();
                    // create the ValidationErrorResponse object
                    var errorResponse = new ValidationErrorResponse
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(errorResponse);
                };
            });
            return services;
        }

        private static IServiceCollection AddWebServices(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            return services;
        }
        private static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            services.AddIdentityCore<AppUser>(option =>
            {
                option.Password.RequireDigit = true;
                option.Password.RequireLowercase = true;
                option.Password.RequireUppercase = true;
                option.Password.RequireNonAlphanumeric = false;
                option.Password.RequiredLength = 6;


                option.User.RequireUniqueEmail = true;

            }).AddRoles<IdentityRole>().AddEntityFrameworkStores<IdentityStoreDbContext>();
            return services;
        }


        #endregion


        #region Web Collections
        public static async Task<WebApplication> AddConfigurationMiddleware(this WebApplication app)
        {
           app.UseGlobalMiddleware();
            //D:\Route\Back-End\C#\WebAPI\Store\Store.Web\wwwroot\images\products\
            app.UseStaticFiles();
            await app.DataSeed();

            // Global Error Handling Middleware
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors("AllowAll");
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            return app;
        }

        private static WebApplication UseGlobalMiddleware(this WebApplication app)
        {
            app.UseMiddleware<GlobalErrorHandlingMiddleware>();
            return app;
        }

        private static async Task<WebApplication> DataSeed(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                await dbInitializer.InitializeAsync();
                await dbInitializer.InitializeIdentityAsync();
            }
            return app;
        }

        #endregion

    }
}
