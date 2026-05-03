using L3C2WebAPI.Services.Dtos;
using L3C2WebAPI.Services.Dtos.Request;

namespace L3C2WebAPI.Services.Interfaces
{
	public interface IAuthService
	{
		Task<string> RegisterStudentAsync(RegisterDto regsiterDto);
		Task<LoginResponse> LoginUser(LoginDto loginDto);
	}
}
