using L3C2WebAPI.Data.Entities;
using L3C2WebAPI.Services.Dtos.Request;
using L3C2WebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace L3C2WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CoursesController(ICoursesService coursesService) : ControllerBase
	{
		[HttpPost]
		public async Task<ActionResult> CreateCourse(CreateCourseDto courseDto)
		{
			var response = await coursesService.AddCourseAsync(courseDto);
			return Ok(response);
		}

		[Authorize]
		[HttpGet]
		public IActionResult GetCourse()
		{
			return Ok("Computing, Networking");
		}
	}
}
