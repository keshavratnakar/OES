using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Dtos.Choices;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChoiceController : ControllerBase
    {
        private readonly OnlineExamDbContext _context;
        public ChoiceController(OnlineExamDbContext context)
        {
            _context = context;
        }

        [HttpGet("{questionId}")]
        public async Task<ActionResult<IEnumerable<ChoiceDto>>> GetChoices(int questionId)
        {
            var choices = await _context.Choices
                .Where(c => c.QuestionId == questionId)
                .Select(c => new ChoiceDto
                {
                    Id = c.Id,
                    QuestionId = c.QuestionId,
                    Text = c.Content,
                    IsCorrect = c.IsCorrect
                }).ToListAsync();
            return Ok(choices);
        }

        // POST: api/Choices
        [HttpPost]
        public async Task<ActionResult> CreateChoice([FromBody] ChoiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify that the question exists
            var questionExists = await _context.Questions.AnyAsync(q => q.Id == dto.QuestionId);
            if (!questionExists)
                return BadRequest(new { message = "Question does not exist" });

            var choice = new Choice
            {
                QuestionId = dto.QuestionId,
                Content = dto.Text,
                IsCorrect = dto.IsCorrect
            };

            _context.Choices.Add(choice);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Choice created successfully", choiceId = choice.Id });
        }

        // PUT: api/Choices/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateChoice(int id, [FromBody] ChoiceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var choice = await _context.Choices.FindAsync(id);
            if (choice == null)
                return NotFound(new { message = "Choice not found" });

            // Update properties
            choice.Content = dto.Text;
            choice.IsCorrect = dto.IsCorrect;
            // Note: Typically you wouldn't change QuestionId, but if needed:
            // choice.QuestionId = dto.QuestionId;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Choice updated successfully" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ChoiceExists(id))
                    return NotFound(new { message = "Choice not found" });
                throw;
            }
        }

        // DELETE: api/Choices/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteChoice(int id)
        {
            var choice = await _context.Choices.FindAsync(id);
            if (choice == null)
                return NotFound(new { message = "Choice not found" });

            _context.Choices.Remove(choice);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Choice deleted successfully" });
        }

        [HttpDelete("question/{questionId}")]
        public async Task<ActionResult> DeleteChoicesByQuestion(int questionId)
        {
            var choices = await _context.Choices
                .Where(c => c.QuestionId == questionId)
                .ToListAsync();

            if (!choices.Any())
                return NotFound(new { message = "No choices found for this question" });

            _context.Choices.RemoveRange(choices);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{choices.Count} choices deleted successfully" });
        }

        // Helper method
        private async Task<bool> ChoiceExists(int id)
        {
            return await _context.Choices.AnyAsync(e => e.Id == id);
        }

    }
}
