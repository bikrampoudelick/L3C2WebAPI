using Microsoft.EntityFrameworkCore;

namespace L3C2WebAPI.Data.Entities
{
	[PrimaryKey(nameof(StudentId),nameof(CourseId))]
	public class Enrollment
	{
		public int StudentId { get; set; }
		public Student? Student { get; set; }

		public int CourseId { get; set; }
		public Course? Course { get; set; }

		public DateTime EnrolledDate { get; set; }
	}
}
