using System.ComponentModel.DataAnnotations;

namespace L3C2WebAPI.Services.Dtos.Request
{
	public class CreateModuleDto
	{
		[Required]
		public string Title { get; set; }

		[Required]
		public int Credits { get; set; }
	}
}
