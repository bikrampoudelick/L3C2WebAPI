using L3C2WebAPI.Data.Entities;
using L3C2WebAPI.Services.Dtos.Request;

namespace L3C2WebAPI.Services.Interfaces
{
	public interface ICoursesService
	{
		public Task<string> AddCourseAsync(CreateCourseDto course);
	}
}
