using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Dtos.Exams;
using OnlineExamSystem.Models;

namespace OnlineExamBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamsController : ControllerBase
    {
        private readonly OnlineExamDbContext _context;

        public ExamsController(OnlineExamDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Exam>>> GetExams()
        {
            var exams = await _context.Exams
        .Select(e => new ExamDto
        {
            Id = e.Id,
            Title = e.Title,
            StartTime = e.StartTime,
            EndTime = e.EndTime
        })
        .ToListAsync();

            return Ok(exams); ;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Exam>> GetExam(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null) 
                return NotFound();

            var examDto = new ExamDto
            {
                Id = exam.Id,
                Title = exam.Title
            };
            return Ok(examDto);

        }

        [HttpPost]
        public async Task<ActionResult<Exam>> PostExam(CreateExamDto dto)
        {
            var exam = new Exam { Title = dto.Title };
            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetExam), new { id = exam.Id }, new ExamDto { Id = exam.Id, Title = exam.Title });
        }

      
        // PUT: api/Exams/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExam(int id, [FromBody] UpdateExamDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exam = await _context.Exams.FindAsync(id);

            if (exam == null)
                return NotFound(new { message = "Exam not found" });

            // Validate times
            if (dto.StartTime >= dto.EndTime)
                return BadRequest(new { message = "End time must be after start time" });

            // Update properties from DTO
            exam.Title = dto.Title;
            exam.Description = dto.Description;
            exam.DurationMinutes = dto.DurationMinutes;
            exam.StartTime = dto.StartTime;
            exam.EndTime = dto.EndTime;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Exam updated successfully" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExamExists(id))
                    return NotFound(new { message = "Exam not found" });
                throw;
            }
        }

        // Helper method
        private async Task<bool> ExamExists(int id)
        {
            return await _context.Exams.AnyAsync(e => e.Id == id);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null) return NotFound();
            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
