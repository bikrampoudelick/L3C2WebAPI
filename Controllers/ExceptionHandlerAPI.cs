using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace L3C2WebAPI.Controllers
{
	[Route("exception")]
	[ApiController]
	public class ExceptionHandlerAPI : ControllerBase
	{
		[HttpGet, HttpPost, HttpDelete, HttpPut, HttpPatch]
		public IActionResult HandleException()
		{
			return Problem(
				detail:"Exception has occured. Something went wrong",
				statusCode:500
				);
		}

	}
}
