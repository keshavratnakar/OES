using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Dtos.Attempt;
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttemptDto>>> GetAttempts()
        {
            var attempts = await _context.Attempts
                .Include(a => a.User)
                .Include(a => a.Exam)
                .Include(a => a.Answers)
                .Select(a => new AttemptDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    UserName = a.User.Username,
                    ExamId = a.ExamId,
                    ExamTitle = a.Exam.Title,
                    StartTime = a.StartedAt,
                    EndTime = a.SubmittedAt,
                    Status = a.Status,
                    Score = a.Score,
                    TotalAnswers = a.Answers != null ? a.Answers.Count : 0
                })
                .ToListAsync();

            return Ok(attempts);
        }

        // GET: api/Attempts/{id}
        // Get a single attempt by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<AttemptDto>> GetAttempt(int id)
        {
            var attempt = await _context.Attempts
                .Where(a => a.Id == id)
                .Include(a => a.User)
                .Include(a => a.Exam)
                .Include(a => a.Answers)
                .Select(a => new AttemptDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    UserName = a.User.Username,
                    ExamId = a.ExamId,
                    ExamTitle = a.Exam.Title,
                    StartTime = a.StartedAt,
                    EndTime = a.SubmittedAt,
                    Status = a.Status,
                    Score = a.Score,
                    TotalAnswers = a.Answers != null ? a.Answers.Count : 0
                })
                .FirstOrDefaultAsync();

            if (attempt == null)
                return NotFound(new { message = "Attempt not found" });

            return Ok(attempt);
        }

        [HttpPost("start")]
        public async Task<ActionResult> StartAttempt([FromBody] CreateAttemptDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verify user exists
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return BadRequest(new { message = "User does not exist" });

            // Verify exam exists
            var exam = await _context.Exams.FindAsync(dto.ExamId);
            if (exam == null)
                return BadRequest(new { message = "Exam does not exist" });

           

            // Optional: Check if user already has an active attempt for this exam
            var activeAttempt = await _context.Attempts
                .FirstOrDefaultAsync(a => a.UserId == dto.UserId
                    && a.ExamId == dto.ExamId
                    && a.Status == "in_progress");

            if (activeAttempt != null)
                return BadRequest(new { message = "You already have an active attempt for this exam", attemptId = activeAttempt.Id });

            // Create new attempt
            var attempt = new Attempt
            {
                UserId = dto.UserId,
                ExamId = dto.ExamId,
                StartedAt = DateTime.UtcNow,
                SubmittedAt = null,
                Status = "in_progress",
                Score = null
            };

            _context.Attempts.Add(attempt);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Attempt started successfully",
                attemptId = attempt.Id,
                startedAt = attempt.StartedAt
            });
        }

        // PUT: api/Attempts/{id}/submit
        // Submit an attempt (for students)
        // PUT: api/Attempts/{id}/submit
        [HttpPut("{id}/submit")]
        public async Task<ActionResult> SubmitAttempt(int id)
        {
            // Get attempt
            var attempt = await _context.Attempts.FindAsync(id);

            if (attempt == null)
                return NotFound(new { message = "Attempt not found" });

            if (attempt.Status == "submitted")
                return BadRequest(new { message = "Attempt already submitted" });

            // Get all answers with their details
            var answers = await _context.Answers
                .Where(a => a.AttemptId == id)
                .Include(a => a.AnswerChoices)
                .Include(a => a.Question)
                    .ThenInclude(q => q.Choices)
                .ToListAsync();

            // Update attempt status
            attempt.SubmittedAt = DateTime.UtcNow;
            attempt.Status = "submitted";

            // Auto-grade MCQ questions
            decimal totalScore = 0;

            foreach (var answer in answers)
            {
                if (answer.Question?.QuestionType == "mcq_single" ||
                    answer.Question?.QuestionType == "mcq_multiple")
                {
                    // Get correct choice IDs
                    var correctChoiceIds = answer.Question.Choices
                        .Where(c => c.IsCorrect)
                        .Select(c => c.Id)
                        .OrderBy(id => id)
                        .ToList();

                    // Get selected choice IDs
                    var selectedChoiceIds = answer.AnswerChoices
                        .Select(ac => ac.ChoiceId)
                        .OrderBy(id => id)
                        .ToList();

                    // Check if correct
                    bool isCorrect = correctChoiceIds.SequenceEqual(selectedChoiceIds);

                    answer.ScoreAwarded = isCorrect ? (answer.Question.Marks ?? 1) : 0;
                    answer.GradedAt = DateTime.UtcNow;

                    totalScore += answer.ScoreAwarded.Value;
                }
            }

            attempt.Score = totalScore;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Attempt submitted successfully",
                score = attempt.Score,
                submittedAt = attempt.SubmittedAt
            });
        }

        [HttpPut("{id}/score")]
        public async Task<ActionResult> UpdateScore(int id, [FromBody] UpdateScoreDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var attempt = await _context.Attempts.FindAsync(id);
            if (attempt == null)
                return NotFound(new { message = "Attempt not found" });

            if (attempt.Status != "submitted")
                return BadRequest(new { message = "Attempt must be submitted first" });

            attempt.Score = dto.Score;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Score updated successfully", score = attempt.Score });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAttempt(int id)
        {
            var attempt = await _context.Attempts
                .Include(a => a.Answers)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attempt == null)
                return NotFound(new { message = "Attempt not found" });

            _context.Attempts.Remove(attempt);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Attempt deleted successfully" });
        }
        // Helper method
        private async Task<bool> AttemptExists(int id)
        {
            return await _context.Attempts.AnyAsync(e => e.Id == id);
        }
    }
}
