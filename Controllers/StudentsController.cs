using L3C2WebAPI.Data;
using L3C2WebAPI.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace L3C2WebAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class StudentsController(AppDbContext _context) : ControllerBase
	{
		//private AppDbContext _context;

		//public StudentsController(AppDbContext context)
		//{
		//	_context = context;
		//}
		
		private static readonly List<Student> students = [];

		[HttpPost]
		public async Task<ActionResult> CreateStudent(Student student)
		{
			_context.Students.Add(student);
			await _context.SaveChangesAsync();
			return Created();

		}

		[Authorize]
		[HttpGet]
		public async Task<List<Student>> GetAllStudents()
		{
			return await _context.Students.ToListAsync();
		}

		[HttpGet("{id:int}")]
		public IActionResult GetStudentById(int id)
		{
			Student? student = _context.Students.FirstOrDefault(s => s.Id == id );
			return student is null ? NotFound() : Ok(student);

		}

		[HttpPut("update/{id:int}")]
		public IActionResult UpdateStudent([FromRoute]int id, [FromBody]Student updatedStudent)
		{
			Student? student = students.FirstOrDefault(s => s.Id == id);
			if(student is null)
			{
				return NotFound();
			}
			//student.Name = updatedStudent.Name;
			//student.Age = updatedStudent.Age;
			//student.Email = updatedStudent.Email;

			return Ok("Successfully Updated!");
		}

		[HttpDelete("delete/{id:int}")]
		public IActionResult DeleteStudent(int id)
		{
			Student? student = students.FirstOrDefault(s => s.Id == id);
			if (student is null)
			{
				return NotFound();
			}

			students.Remove(student);
			return Ok("Successfully Removed");
		}

		[HttpGet("/setting")]
		public IActionResult GetStudentFromSetting(IOptionsMonitor<Student> options)
		{
			//int id = Convert.ToInt32(_configuration["Student:Id"]);
			//string name = _configuration["Student:Name"]!;
			//int age = Convert.ToInt32(_configuration["Student:Age"]);
			//string email = _configuration["Student:Email"]!;

			//Student student = new Student
			//					{
			//						Id = id,
			//						Name = name,
			//						Age = age,
			//						Email = email
			//					};


			Student student = options.CurrentValue;


			return Ok(student);

		}

		[HttpGet("{id:int}/courses")]
		public async Task<IActionResult> GetStudentCourse(int id)
		{
			var data = await _context.Students.Select(
					s => new
					{
						StudentId = s.Id,
						FullName = s.FirstName + " " + s.LastName,
						CourseId = s.Enrollment == null ? (int?)null : s.Enrollment.CourseId,
						CourseName = s.Enrollment == null ? null : s.Enrollment.Course!.Name
					}
					).ToListAsync();

			return Ok(data);
		}

		[HttpGet("count")]
		public async Task<IActionResult> GetStudentsCount()
		{
			int count = await _context.Students.CountAsync();
			return Ok(new {StudentCount = count });
		}

		[HttpGet("filter")]
		public IActionResult GetFilteredStudents(string? firstName, string? lastName)
		{
			IQueryable<Student> students = _context.Students;
			if (!string.IsNullOrEmpty(firstName))
			{
				students = students.Where(s => s.FirstName == firstName);
			}
			if (!string.IsNullOrEmpty(lastName))
			{
				students = students.Where(s => s.LastName == lastName);
			}

			List<Student> filteredStudents = students.ToList();
			return Ok(filteredStudents);
		}


	}
}
