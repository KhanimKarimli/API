using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using VisionBackend.DAL;
using VisionBackend.Entities.DTOs;
using VisionBackend.Entities.DTOs.StudentDTOs;
using VisionBackend.Entities.EfCore;

namespace VisionBackend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly VisionDbContext _context;
      
        public StudentsController(VisionDbContext context)
        {
            _context = context;
        }
        [HttpGet]
		//     public List<Student> GetStudents()
		//     {
		//return _context.Students.ToList();
		//     }

		//public IActionResult GetStudents()
		//{
		//	return Ok(_context.Students.ToList());
		//}

		//public IActionResult GetStudents()
		//{
		//	return StatusCode(20, _context.Students.ToList());
		//}

		//public IActionResult GetStudents()
		//{
		//	return StatusCode((int)HttpStatusCode.OK, _context.Students.ToList());
		//}

		public async Task<IActionResult> GetStudents()
		{
			var result=await _context.Students.ToListAsync();
			return StatusCode((int)HttpStatusCode.OK, result);
		}

		[HttpGet]
		public async Task<IActionResult> GetStudentById(int Id)
		{
			Student student = _context.Students.FirstOrDefault(x => x.Id==Id);
			return StatusCode((int)HttpStatusCode.Found, student);
		}

		[HttpPost]
		//public async Task<IActionResult> CreateStudent(Student student)
		//{
		//	await _context.Students.AddAsync(student);
		//	await _context.SaveChangesAsync();
		//	// return StatusCode((int)HttpStatusCode.Created,student) ve ya hecne qaytarmasin
		//	return NoContent();
		//}

		public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
		{
			Student student = new Student
			{
				Name=dto.Name,
				Surname=dto.Surname,
				Age=dto.Age,
			};
			await _context.Students.AddAsync(student);
			await _context.SaveChangesAsync();
			// return StatusCode((int)HttpStatusCode.Created,student) ve ya hecne qaytarmasin
			return NoContent();
		}

		[HttpDelete]
		public IActionResult DeleteStudent(int Id)
		{
			Student student= _context.Students.FirstOrDefault(x=>x.Id==Id);
			 _context.Students.Remove(student);
			 _context.SaveChanges();
			// return StatusCode((int)HttpStatusCode.Created,student) ve ya hecne qaytarmasin
			return NoContent();
		}

		[HttpPut]
		public async Task<IActionResult> UpdateStudent(int Id, UpdateStudentDto dto)
		{
			Student student = await _context.Students.FirstOrDefaultAsync(x => x.Id==Id);
			student.Name=dto.Name;
			student.Surname=dto.Surname;
			student.Age=dto.Age;
			_context.Students.Update(student);
			await _context.SaveChangesAsync();
			// return StatusCode((int)HttpStatusCode.Created,student) ve ya hecne qaytarmasin
			return NoContent();
		}
	}
}
