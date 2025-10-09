using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttemptsController : ControllerBase
    {
        private readonly OnlineExamDbContext _context;

        public AttemptsController(OnlineExamDbContext context)
        {
            _context = context;
        }

        // GET: api/Attempts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Attempt>>> GetAttempts()
        {
            return await _context.Attempts
                .Include(a => a.User)
                .Include(a => a.Exam)
                .ToListAsync();
        }

        // GET: api/Attempts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Attempt>> GetAttempt(int id)
        {
            var attempt = await _context.Attempts
                .Include(a => a.User)
                .Include(a => a.Exam)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attempt == null) return NotFound();
            return attempt;
        }

        // POST: api/Attempts
        [HttpPost]
        public async Task<ActionResult<Attempt>> PostAttempt(Attempt attempt)
        {
            _context.Attempts.Add(attempt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAttempt), new { id = attempt.Id }, attempt);
        }

        // PUT: api/Attempts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAttempt(int id, Attempt attempt)
        {
            if (id != attempt.Id) return BadRequest();

            _context.Entry(attempt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Attempts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttempt(int id)
        {
            var attempt = await _context.Attempts.FindAsync(id);
            if (attempt == null) return NotFound();

            _context.Attempts.Remove(attempt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
