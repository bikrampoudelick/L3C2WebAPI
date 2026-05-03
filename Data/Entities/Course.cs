using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3C2WebAPI.Data.Entities
{
	public class Course
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public string Name { get; set; } = null!;

		public int DurationYears { get; set; }

		//Navigation Property
		public List<Enrollment>? Enrollments { get; set; } 
	}
}
