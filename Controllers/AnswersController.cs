using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Dtos.Answer;
using OnlineExamSystem.Models;

namespace OnlineExamBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswersController : ControllerBase
    {
        private readonly OnlineExamDbContext _context;

        public AnswersController(OnlineExamDbContext context)
        {
            _context = context;
        }

        // GET: api/Answers/attempt/{attemptId}
        // Get all answers for a specific attempt
        [HttpGet("attempt/{attemptId}")]
        public async Task<ActionResult<IEnumerable<AnswerDto>>> GetAnswersByAttempt(int attemptId)
        {
            var answers = await _context.Answers
                .Where(a => a.AttemptId == attemptId)
                .Include(a => a.Question)
                .Include(a => a.AnswerChoices)
                    .ThenInclude(ac => ac.Choice)
                .Select(a => new AnswerDto
                {
                    Id = a.Id,
                    AttemptId = a.AttemptId,
                    QuestionId = a.QuestionId,
                    AnswerText = a.AnswerText,
                    ScoreAwarded = a.ScoreAwarded,
                    GradedBy = a.GradedBy,
                    GradedAt = a.GradedAt,
                    SelectedChoiceIds = a.AnswerChoices.Select(ac => ac.ChoiceId).ToList()
                })
                .ToListAsync();

            if (!answers.Any())
                return NotFound(new { message = "No answers found for this attempt" });

            return Ok(answers);
        }

        // GET: api/Answers/{id}
        // Get a single answer by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<AnswerDto>> GetAnswer(int id)
        {
            var answer = await _context.Answers
                .Where(a => a.Id == id)
                .Include(a => a.Question)
                .Include(a => a.AnswerChoices)
                    .ThenInclude(ac => ac.Choice)
                .Select(a => new AnswerDto
                {
                    Id = a.Id,
                    AttemptId = a.AttemptId,
                    QuestionId = a.QuestionId,
                    AnswerText = a.AnswerText,
                    ScoreAwarded = a.ScoreAwarded,
                    GradedBy = a.GradedBy,
                    GradedAt = a.GradedAt,
                    SelectedChoiceIds = a.AnswerChoices.Select(ac => ac.ChoiceId).ToList()
                })
                .FirstOrDefaultAsync();

            if (answer == null)
                return NotFound(new { message = "Answer not found" });

            return Ok(answer);
        }

        // GET: api/Answers/question/{questionId}/attempt/{attemptId}
        // Get answer for a specific question in an attempt
        [HttpGet("question/{questionId}/attempt/{attemptId}")]
        public async Task<ActionResult<AnswerDto>> GetAnswerByQuestionAndAttempt(int questionId, int attemptId)
        {
            var answer = await _context.Answers
                .Where(a => a.QuestionId == questionId && a.AttemptId == attemptId)
                .Include(a => a.AnswerChoices)
                    .ThenInclude(ac => ac.Choice)
                .Select(a => new AnswerDto
                {
                    Id = a.Id,
                    AttemptId = a.AttemptId,
                    QuestionId = a.QuestionId,
                    AnswerText = a.AnswerText,
                    ScoreAwarded = a.ScoreAwarded,
                    GradedBy = a.GradedBy,
                    GradedAt = a.GradedAt,
                    SelectedChoiceIds = a.AnswerChoices.Select(ac => ac.ChoiceId).ToList()
                })
                .FirstOrDefaultAsync();

            if (answer == null)
                return NotFound(new { message = "Answer not found" });

            return Ok(answer);
        }


        // POST: api/Answers
        // Submit an answer (for students)
        [HttpPost]
        public async Task<ActionResult> CreateAnswer([FromBody] CreateAnswerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify attempt exists
            var attemptExists = await _context.Attempts.AnyAsync(a => a.Id == dto.AttemptId);
            if (!attemptExists)
                return BadRequest(new { message = "Attempt does not exist" });

            // Verify question exists
            if (dto.QuestionId.HasValue)
            {
                var questionExists = await _context.Questions.AnyAsync(q => q.Id == dto.QuestionId.Value);
                if (!questionExists)
                    return BadRequest(new { message = "Question does not exist" });
            }

            // Check if answer already exists for this question and attempt
            var existingAnswer = await _context.Answers
                .FirstOrDefaultAsync(a => a.AttemptId == dto.AttemptId && a.QuestionId == dto.QuestionId);

            if (existingAnswer != null)
                return BadRequest(new { message = "Answer already submitted for this question" });

            var answer = new Answer
            {
                AttemptId = dto.AttemptId,
                QuestionId = dto.QuestionId,
                AnswerText = dto.AnswerText,
                ScoreAwarded = null, // Not graded yet
                GradedBy = null,
                GradedAt = null
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            // Add selected choices (for MCQ questions)
            if (dto.SelectedChoiceIds != null && dto.SelectedChoiceIds.Any())
            {
                foreach (var choiceId in dto.SelectedChoiceIds)
                {
                    var answerChoice = new AnswerChoice
                    {
                        AnswerId = answer.Id,
                        ChoiceId = choiceId
                    };
                    _context.AnswerChoices.Add(answerChoice);
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Answer submitted successfully", answerId = answer.Id });
        }


        // PUT: api/Answers/{id}
        // Update an answer (for students before submission deadline or teachers for grading)
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAnswer(int id, [FromBody] CreateAnswerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var answer = await _context.Answers
                .Include(a => a.AnswerChoices)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (answer == null)
                return NotFound(new { message = "Answer not found" });

            // Update answer text
            answer.AnswerText = dto.AnswerText;

            // Update selected choices (for MCQ)
            if (dto.SelectedChoiceIds != null)
            {
                // Remove old choices
                _context.AnswerChoices.RemoveRange(answer.AnswerChoices);

                // Add new choices
                foreach (var choiceId in dto.SelectedChoiceIds)
                {
                    var answerChoice = new AnswerChoice
                    {
                        AnswerId = answer.Id,
                        ChoiceId = choiceId
                    };
                    _context.AnswerChoices.Add(answerChoice);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Answer updated successfully" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await AnswerExists(id))
                    return NotFound(new { message = "Answer not found" });
                throw;
            }
        }

        [HttpPut("{id}/grade")]
        public async Task<ActionResult> GradeAnswer(int id, [FromBody] GradeAnswerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var answer = await _context.Answers.FindAsync(id);
            if (answer == null)
                return NotFound(new { message = "Answer not found" });

            answer.ScoreAwarded = dto.ScoreAwarded;
            answer.GradedBy = dto.GradedBy;
            answer.GradedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Answer graded successfully" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await AnswerExists(id))
                    return NotFound(new { message = "Answer not found" });
                throw;
            }
        }

        // DELETE: api/Answers/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAnswer(int id)
        {
            var answer = await _context.Answers
                .Include(a => a.AnswerChoices)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (answer == null)
                return NotFound(new { message = "Answer not found" });

            _context.Answers.Remove(answer);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Answer deleted successfully" });
        }



        [HttpDelete("attempt/{attemptId}")]
        public async Task<ActionResult> DeleteAnswersByAttempt(int attemptId)
        {
            var answers = await _context.Answers
                .Where(a => a.AttemptId == attemptId)
                .Include(a => a.AnswerChoices)
                .ToListAsync();

            if (!answers.Any())
                return NotFound(new { message = "No answers found for this attempt" });

            _context.Answers.RemoveRange(answers);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{answers.Count} answers deleted successfully" });
        }

        // Helper method
        private async Task<bool> AnswerExists(int id)
        {
            return await _context.Answers.AnyAsync(e => e.Id == id);
        }
    }
}

