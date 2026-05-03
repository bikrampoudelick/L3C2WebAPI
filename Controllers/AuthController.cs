using L3C2WebAPI.Services.Dtos.Request;
using L3C2WebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace L3C2WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController(IAuthService authService) : ControllerBase
	{
		[HttpPost("register/student")]
		public async Task<string> RegisterUser(RegisterDto registerDto)
		{
			var result = await authService.RegisterStudentAsync(registerDto);
			return result;
		}

		[HttpPost("login")]
		public async Task<IActionResult> LoginUser(LoginDto loginDto)
		{
			var loginResponse = await authService.LoginUser(loginDto);
			if (!loginResponse.Success)
			{
				return Unauthorized(loginResponse);
			}
			return Ok(loginResponse);
		}
	}
}
