using Store.Domain.Exceptions.BadRequest;
using Store.Domain.Exceptions.NotFound;
using Store.Domain.Exceptions.UnAuthorized;
using Store.Shared.DTOs.ErrorModels;
namespace Store.Web.MiddleWare
{
    public class GlobalErrorHandlingMiddleware(RequestDelegate _next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
              await  _next.Invoke(context);

                if(context.Response.StatusCode ==  404)
                {
                    context.Response.ContentType = "application/json"; // Set the response content type
                    var errorResponse = new ErrorDetails()
                    {
                        StatusCode = context.Response.StatusCode,
                        Message = $"EndPoint of {context.Request.Path} Doesn't Exist"
                    };


                    await context.Response.WriteAsJsonAsync(errorResponse);
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = ex switch
                {
                    NotFoundException => StatusCodes.Status404NotFound, // Not Found
                    BadRequestException => StatusCodes.Status400BadRequest, // Bad Request
                    UnAuthorizedException => StatusCodes.Status401Unauthorized, // Unauthorized


                    _ => StatusCodes.Status500InternalServerError // Internal Server Error
                }; // Internal Server Error

                // Log the exception details here if needed:
                //-------------------------------------------
                context.Response.ContentType = "application/json"; // Set the response content type
                var errorResponse = new ErrorDetails()
                {
                    StatusCode = context.Response.StatusCode,
                    Message = ex.Message,
                };

                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            // 1. 
            
        }
    }
}
