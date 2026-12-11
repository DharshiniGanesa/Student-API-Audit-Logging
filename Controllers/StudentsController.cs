
using Microsoft.AspNetCore.Mvc;
using StudentLogging.API.Models;

namespace StudentLogging.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static readonly List<Student> students = new()
        {
            new Student { Id = 1, Name = "Anu", Department = "CSE" },
            new Student { Id = 2, Name = "Bala", Department = "ECE" },
            new Student { Id = 3, Name = "Kavin", Department = "IT" }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found.", id);

                    return NotFound("Student not found.");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} was retrieved successfully.", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "Unexpected error while retrieving student with ID {StudentId}.", id);

                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            try
            {
                throw new InvalidOperationException(
                    "Simulated unexpected error for logging test.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "An unexpected error occurred in the Student API.");

                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
