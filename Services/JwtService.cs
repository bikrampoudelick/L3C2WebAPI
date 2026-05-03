using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace L3C2WebAPI.Services
{
	public class JwtService(IConfiguration config)
	{
		public string GenerateToken()
		{
			var jwtOptions = config.GetSection("Jwt");
			var secretKey = jwtOptions["SecretKey"];
			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
			var signingCredentials = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);

			var tokenObj = new JwtSecurityToken(
				issuer: jwtOptions["Issuer"],
				audience: jwtOptions["Audience"],
				claims: [],
				signingCredentials: signingCredentials,
				expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtOptions["ExpiresInMinutes"]))
				);

			return new JwtSecurityTokenHandler().WriteToken(tokenObj);
		}
	}
}
