using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Models;
using Student_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging; //  Added Logging

namespace Student_Management_System.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        private readonly ILogger<StudentController> _logger; // Added Logging

        public StudentController(IStudentService service, ILogger<StudentController> logger) // Modified Constructor
        {
            _service = service;
            _logger = logger; // Added Logging
        }

        // 1. Get All Students
        [HttpGet]
        public IActionResult GetStudents()
        {
            _logger.LogInformation("Fetching all students"); //Added Logging

            var students = _service.GetAllStudents();

            _logger.LogInformation($"Total students: {students.Count}"); //Added Logging

            return Ok(students);
        }

        // 2. Get Student By Id
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            _logger.LogInformation($"Fetching student with ID: {id}"); //Added Logging

            var student = _service.GetStudentById(id);

            if (student == null)
            {
                _logger.LogWarning($"Student not found with ID: {id}"); //Added Logging
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        // 3. Add Student
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            _logger.LogInformation("Adding new student"); //Added Logging

            _service.AddStudent(student);

            _logger.LogInformation($"Student added: {student.Name}"); //Added Logging

            return Ok(student);
        }

        // 4. Update Student
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            //try
            //{
            //    _service.UpdateStudent(id, student);
            //    return Ok("Updated Successfully");
            //}
            //catch (Exception ex)
            //{
            //    return NotFound(ex.Message);
            //}

            _logger.LogInformation($"Updating student with ID: {id}"); //Added Logging

            _service.UpdateStudent(id, student);

            _logger.LogInformation($"Student updated with ID: {id}"); //Added Logging

            return Ok("Updated Successfully");
        }

        // 5. Delete Student
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            //try
            //{
            //    _service.DeleteStudent(id);
            //    return Ok("Deleted Successfully");
            //}
            //catch (Exception ex)
            //{
            //    return NotFound(ex.Message);
            //}

            _logger.LogInformation($"Deleting student with ID: {id}"); //Added Logging

            _service.DeleteStudent(id);

            _logger.LogInformation($"Student deleted with ID: {id}"); //Added Logging

            return Ok("Deleted Successfully");
        }
    }
}