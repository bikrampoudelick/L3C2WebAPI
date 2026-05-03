
namespace L3C2WebAPI.Middlewares
{
	public class RequestLogger(RequestDelegate next, ILogger<RequestLogger> logger)
	{
		public async Task InvokeAsync(HttpContext context)
		{
			//request
			logger.LogInformation("Hello form Middleware");
			await next(context);
		}
	}
}
