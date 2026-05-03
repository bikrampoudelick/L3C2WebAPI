using L3C2WebAPI.Services.Dtos;
using L3C2WebAPI.Services.Dtos.Request;
using L3C2WebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace L3C2WebAPI.Services.Implementation
{
	public class AuthService(
		UserManager<IdentityUser<long>> userManager,
		SignInManager<IdentityUser<long>> signInManager,
		JwtService _jwtService
		) : IAuthService
	{

		public async Task<string> RegisterStudentAsync(RegisterDto registerDto)
		{
			IdentityUser<long> user = new IdentityUser<long>
			{
				Email = registerDto.Email,
				PhoneNumber = registerDto.Phone,
				UserName = registerDto.Email


			};

			var result = await userManager.CreateAsync(user,registerDto.Password);
			if(!result.Succeeded)
			{
				return result.ToString();
			}

			var roleResult = await userManager.AddToRoleAsync(user, "Student");
			if(!roleResult.Succeeded)
			{
				await userManager.DeleteAsync(user);
				return "Failed to Assign the role";
			}

			return "Success";

		}

		public async Task<LoginResponse> LoginUser(LoginDto loginDto)
		{
			var signInResult = await signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password,isPersistent: false,lockoutOnFailure: false);
			if(!signInResult.Succeeded)
			{
				return new LoginResponse
				{
					Success = false,
					Message = "Invalid Password or Email"
				};
			}

			var token = _jwtService.GenerateToken();

			return new LoginResponse
			{
				Success = true,
				Message = "Login Success",
				Token = token
			};






		}
	}
}
