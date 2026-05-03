using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace L3C2WebAPI.Models
{
	public class Student
	{
		public int Id { get; set; }

		[Required(ErrorMessage ="The name is requried")]
		public string Name { get; set; }

		[Range(15,40)]
		public int Age { get; set; }

		[Required]
		[EmailAddress]
		public string Email { get; set; }
	}
}
