
using Microsoft.AspNetCore.Mvc;
using Module6_StudentDirectoryAPI.Models;
using System.Runtime.InteropServices;

namespace Module6_StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        static List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE" },
            new Student { Id = 2, Name = "Priya", Department = "ECE" },
            new Student { Id = 3, Name = "Karthik", Department = "IT" }
        };

        // GET: api/students
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudent),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            students.Remove(student);

            return Ok("Student deleted successfully");
        }
    }
}
