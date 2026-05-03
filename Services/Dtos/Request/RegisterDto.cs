using System.ComponentModel.DataAnnotations;

namespace L3C2WebAPI.Services.Dtos.Request
{
	public class RegisterDto
	{
		[Required]
		[EmailAddress]
		public string Email { get; set; }
		[Required]
		public string FirstName { get; set; }
		[Required]
		public string LastName { get; set; }
		[Required]
		public string Phone { get; set; }
		[Required]
		public DateTime DateOfBirth { get; set; }

		[Required]
		public string Password { get; set; }
	}
}
