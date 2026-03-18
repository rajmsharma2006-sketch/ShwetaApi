using Microsoft.AspNetCore.Mvc;
using StudentAPI.Data;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAll()
        {
            _logger.LogInformation("Fetching all students");
            return Ok(StudentStore.Students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public ActionResult<Student> GetById(int id)
        {
            var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} not found", id);
                return NotFound(new { message = $"Student with ID {id} not found." });
            }
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> Create([FromBody] Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.Name))
                return BadRequest(new { message = "Invalid student data." });

            student.Id = StudentStore.Students.Any()
                ? StudentStore.Students.Max(s => s.Id) + 1
                : 1;

            StudentStore.Students.Add(student);
            _logger.LogInformation("Created student with ID {Id}", student.Id);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Student updated)
        {
            var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound(new { message = $"Student with ID {id} not found." });

            student.Name   = updated.Name;
            student.Email  = updated.Email;
            student.Age    = updated.Age;
            student.Course = updated.Course;

            _logger.LogInformation("Updated student with ID {Id}", id);
            return Ok(student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound(new { message = $"Student with ID {id} not found." });

            StudentStore.Students.Remove(student);
            _logger.LogInformation("Deleted student with ID {Id}", id);
            return Ok(new { message = $"Student {id} deleted successfully." });
        }
    }
}
