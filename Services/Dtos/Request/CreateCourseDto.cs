using System.ComponentModel.DataAnnotations;

namespace L3C2WebAPI.Services.Dtos.Request
{
	public class CreateCourseDto
	{
		[Required]
		public required string Name { get; set; }

		[Range(1, 4)]
		public int DurationYears { get; set; }

		public ICollection<CreateModuleDto>? Modules { get; set; }
	}
}
