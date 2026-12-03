using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentHobbiesAPI.Data;
using StudentHobbiesAPI.Models;

namespace StudentHobbiesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HobbiesController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Get one hobby or the first five hobbies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hobby>>> GetHobbies(
            [FromQuery] int? id)
        {
            if (id.HasValue && id.Value != 0)
            {
                var hobby = await _context.Hobbies.FindAsync(id.Value);

                if (hobby == null)
                {
                    return NotFound();
                }

                return Ok(hobby);
            }

            var hobbies = await _context.Hobbies
                .OrderBy(h => h.HobbyId)
                .Take(5)
                .ToListAsync();

            return Ok(hobbies);
        }

        // CREATE: Add a hobby
        [HttpPost]
        public async Task<ActionResult<Hobby>> CreateHobby(Hobby hobby)
        {
            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetHobbies),
                new { id = hobby.HobbyId },
                hobby);
        }

        // UPDATE: Edit a hobby
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHobby(
            int id, Hobby hobby)
        {
            if (id != hobby.HobbyId)
            {
                return BadRequest();
            }

            var existingHobby = await _context.Hobbies.FindAsync(id);

            if (existingHobby == null)
            {
                return NotFound();
            }

            existingHobby.HobbyName = hobby.HobbyName;
            existingHobby.Category = hobby.Category;
            existingHobby.SkillLevel = hobby.SkillLevel;
            existingHobby.HoursPerWeek = hobby.HoursPerWeek;
            existingHobby.Description = hobby.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: Remove a hobby
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHobby(int id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null)
            {
                return NotFound();
            }

            _context.Hobbies.Remove(hobby);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}