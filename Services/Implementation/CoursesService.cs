using L3C2WebAPI.Data;
using L3C2WebAPI.Data.Entities;
using L3C2WebAPI.Services.Dtos.Request;
using L3C2WebAPI.Services.Interfaces;

namespace L3C2WebAPI.Services.Implementation
{
	public class CoursesService(AppDbContext dbContext) : ICoursesService
	{
		public async Task<string> AddCourseAsync(CreateCourseDto courseDto)
		{

			dbContext.Courses.Add(new Course());
			await dbContext.SaveChangesAsync();
			return "Course added successfully";
		}
	}
}
