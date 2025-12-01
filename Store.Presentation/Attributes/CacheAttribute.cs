using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Store.Service.Abstractions;
using Store.Service.Abstractions.Cashes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentation.Attributes
{
    public class CacheAttribute(int TimeInSec) : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cacheService = context.HttpContext.RequestServices.GetService<IServiceManager>().CacheService;
            var cacheKey = GetCacheKey(context.HttpContext.Request);
            var cachedResponse =await cacheService.GetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResponse))
            {
                var response = new ContentResult
                    {
                    Content = cachedResponse,
                    ContentType = "application/json",
                    StatusCode = 200
                };
                context.Result = response;
                return;
            }
            var actionResultContext = await next.Invoke();
            if (actionResultContext.Result is OkObjectResult okObjectResult)
            {
                await cacheService.SetAsync(cacheKey, okObjectResult.Value!, TimeSpan.FromSeconds(TimeInSec));
            }


        }
        private static string GetCacheKey(HttpRequest httpRequest)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append(httpRequest.Path);
            foreach (var item in httpRequest.Query)
            {
                keyBuilder.Append($"|{item.Key}-{item.Value}");
            }
            return keyBuilder.ToString();

        }

    }
}
