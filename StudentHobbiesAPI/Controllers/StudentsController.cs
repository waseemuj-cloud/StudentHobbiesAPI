using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentHobbiesAPI.Data;
using StudentHobbiesAPI.Models;

namespace StudentHobbiesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Get one student or the first five students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents(
            [FromQuery] int? id)
        {
            if (id.HasValue && id.Value != 0)
            {
                var student = await _context.Students.FindAsync(id.Value);

                if (student == null)
                {
                    return NotFound();
                }

                return Ok(student);
            }

            var students = await _context.Students
                .OrderBy(s => s.StudentId)
                .Take(5)
                .ToListAsync();

            return Ok(students);
        }

        // CREATE: Add a student
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetStudents),
                new { id = student.StudentId },
                student);
        }

        // UPDATE: Edit a student
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(
            int id, Student student)
        {
            if (id != student.StudentId)
            {
                return BadRequest();
            }

            var existingStudent = await _context.Students.FindAsync(id);

            if (existingStudent == null)
            {
                return NotFound();
            }

            existingStudent.FullName = student.FullName;
            existingStudent.College = student.College;
            existingStudent.Program = student.Program;
            existingStudent.YearInProgram = student.YearInProgram;
            existingStudent.FavoriteMajorCourse = student.FavoriteMajorCourse;
            existingStudent.FavoriteElectiveCourse = student.FavoriteElectiveCourse;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: Remove a student
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}