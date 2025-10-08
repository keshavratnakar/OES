using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttemptsController(OnlineExamDbContext db) : ControllerBase
    {
        private readonly OnlineExamDbContext _db = db;

        public record StartAttemptDto(int ExamId, int UserId);
        public record SubmitAnswerDto(int QuestionId, string? AnswerText, List<int>? SelectedChoiceIds);

        [HttpPost("start")]
        public async Task<IActionResult> StartAttempt([FromBody] StartAttemptDto dto)
        {
            var exam = await _db.Exams.FindAsync(dto.ExamId);
            if (exam == null || !exam.IsPublished) return BadRequest("Exam not available");

            var attempt = new Attempt { ExamId = dto.ExamId, UserId = dto.UserId, StartedAt = DateTime.UtcNow, Status = "in_progress" };
            _db.Attempts.Add(attempt);
            await _db.SaveChangesAsync();
            return Ok(new { attempt.Id });
        }

        [HttpPost("{attemptId}/answers")]
        public async Task<IActionResult> SubmitAnswer(int attemptId, [FromBody] SubmitAnswerDto dto)
        {
            var attempt = await _db.Attempts.FindAsync(attemptId);
            if (attempt == null) return NotFound();

            var answer = new Answer { AttemptId = attemptId, QuestionId = dto.QuestionId, AnswerText = dto.AnswerText };
            _db.Answers.Add(answer);
            await _db.SaveChangesAsync();

            if (dto.SelectedChoiceIds?.Any() == true)
            {
                foreach (var c in dto.SelectedChoiceIds)
                    _db.AnswerChoices.Add(new AnswerChoice { AnswerId = answer.Id, ChoiceId = c });

                await _db.SaveChangesAsync();
            }

            return Ok(new { answer.Id });
        }

        [HttpPost("{attemptId}/submit")]
        public async Task<IActionResult> SubmitAttempt(int attemptId)
        {
            var attempt = await _db.Attempts
                .Include(a => a.Answers!).ThenInclude(ans => ans.AnswerChoices!)
                .Include(a => a.Exam!).ThenInclude(e => e.ExamQuestions!).ThenInclude(eq => eq.Question!).ThenInclude(q => q.Choices)
                .FirstOrDefaultAsync(a => a.Id == attemptId);

            if (attempt == null) return NotFound();

            // Grade MCQs
            foreach (var answer in attempt.Answers!)
            {
                if (answer.QuestionId == null) continue;
                var question = await _db.Questions.Include(q => q.Choices).FirstOrDefaultAsync(q => q.Id == answer.QuestionId);
                if (question == null) continue;

                if (question.QuestionType == "mcq_single")
                {
                    var anyCorrect = await _db.AnswerChoices
                        .Include(ac => ac.Choice)
                        .AnyAsync(ac => ac.AnswerId == answer.Id && ac.Choice!.IsCorrect);
                    answer.ScoreAwarded = anyCorrect ? question.Marks : 0m;
                }
                else if (question.QuestionType == "mcq_multiple")
                {
                    var correctIds = question.Choices!.Where(c => c.IsCorrect).Select(c => c.Id).ToList();
                    var selectedIds = answer.AnswerChoices!.Select(ac => ac.ChoiceId).ToList();

                    var anyWrongSelected = await _db.AnswerChoices
                        .Include(ac => ac.Choice)
                        .AnyAsync(ac => ac.AnswerId == answer.Id && !ac.Choice!.IsCorrect);

                    var missingCorrect = correctIds.Except(selectedIds).Any();
                    answer.ScoreAwarded = (!anyWrongSelected && !missingCorrect) ? question.Marks : 0m;
                }
                // descriptive/coding left for manual grading
            }

            await _db.SaveChangesAsync();

            var total = await _db.Answers.Where(a => a.AttemptId == attemptId).SumAsync(a => (decimal?)a.ScoreAwarded) ?? 0m;
            attempt.Score = total;
            attempt.Status = "graded";
            attempt.SubmittedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { attempt.Id, attempt.Score });
        }
    }
}
