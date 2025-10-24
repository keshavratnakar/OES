using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Dtos.Choices;
using OnlineExamSystem.Dtos.Questions;
using OnlineExamSystem.Models;

namespace OnlineExamBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly OnlineExamDbContext _context;

        public QuestionsController(OnlineExamDbContext context)
        {
            _context = context;
        }

        [HttpGet("Teacher")]
        public async Task<ActionResult<IEnumerable<QuestionForTeacherDto>>> GetQuestionsForTeacher(int examId)
        {
            var questions = await _context.Questions
                .Where(q => q.ExamQuestions.Any(eq => eq.ExamId == examId))
                .Include(q => q.Choices)
                .Select(q => new QuestionForTeacherDto
                {
                    Id = q.Id,
                    ExamId = examId,
                    QuestionText = q.QuestionText,
                    QuestionType = q.QuestionType,
                    OptionA = q.Choices.Count > 0 ? q.Choices.ElementAt(0).Content : "",
                    OptionB = q.Choices.Count > 1 ? q.Choices.ElementAt(1).Content : "",
                    OptionC = q.Choices.Count > 2 ? q.Choices.ElementAt(2).Content : "",
                    OptionD = q.Choices.Count > 3 ? q.Choices.ElementAt(3).Content : "",
                    CorrectAnswer = q.Choices.FirstOrDefault(c => c.IsCorrect).Content ?? ""
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpGet("Student/{examId}")]
        public async Task<ActionResult<IEnumerable<QuestionForStudentDto>>> GetQuestionsForStudent(int examId)
        {
            var questions = await _context.Questions
                .Where(q => q.ExamQuestions.Any(eq => eq.ExamId == examId)) // Fixed: use ExamQuestions junction table
                .Include(q => q.Choices)
                .Select(q => new QuestionForStudentDto
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    QuestionType = q.QuestionType,
                    Choices = q.Choices.Select(c => new ChoiceDto
                    {
                        Id = c.Id,
                        Text = c.Content // Add this property
                        // Don't expose IsCorrect to students!
                    }).ToList()
                })
                .ToListAsync();

            return Ok(questions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Question>> GetQuestion(int id)
        {
            var question = await _context.Questions
     .Where(q => q.Id == id)
     .Include(q => q.Choices)
     .Include(q => q.ExamQuestions)
         .ThenInclude(eq => eq.Exam)
     .Select(q => new QuestionDetailsDto
     {
         Id = q.Id,
         QuestionText = q.QuestionText,
         QuestionType = q.QuestionType,
         AuthorId = q.AuthorId,
         Marks = q.Marks,
         CreatedAt = q.CreatedAt,
         Choices = q.Choices.Select(c => new ChoiceDto
         {
             Id = c.Id,
             QuestionId = c.QuestionId,
             Text = c.Content,
             IsCorrect = c.IsCorrect
         }).ToList(),
         ExamIds = q.ExamQuestions.Select(eq => eq.ExamId).ToList(),
         ExamTitles = q.ExamQuestions.Select(eq => eq.Exam.Title).ToList()
     })
     .FirstOrDefaultAsync();

            if (question == null)
                return NotFound(new { message = "Question not found" });

            return Ok(question);
        }

        [HttpPost]
        public async Task<ActionResult> CreateQuestion([FromBody] QuestionForTeacherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var question = new Question
            {
                QuestionText = dto.QuestionText,
                QuestionType = dto.QuestionType,
                AuthorId = dto.AuthorId,
                Marks = dto.Marks ?? 1,
                CreatedAt = DateTime.UtcNow
            };

            // Add choices if this is an MCQ
            if (dto.QuestionType.StartsWith("mcq"))
            {
                if (!string.IsNullOrWhiteSpace(dto.OptionA))
                    question.Choices.Add(new Choice { Content = dto.OptionA, IsCorrect = dto.CorrectAnswer == "A" });
                if (!string.IsNullOrWhiteSpace(dto.OptionB))
                    question.Choices.Add(new Choice { Content = dto.OptionB, IsCorrect = dto.CorrectAnswer == "B" });
                if (!string.IsNullOrWhiteSpace(dto.OptionC))
                    question.Choices.Add(new Choice { Content = dto.OptionC, IsCorrect = dto.CorrectAnswer == "C" });
                if (!string.IsNullOrWhiteSpace(dto.OptionD))
                    question.Choices.Add(new Choice { Content = dto.OptionD, IsCorrect = dto.CorrectAnswer == "D" });
            }

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            // Create ExamQuestion link
            var examQuestion = new ExamQuestion
            {
                ExamId = dto.ExamId,
                QuestionId = question.Id,
                Seq = 1, // Consider calculating proper sequence
                MarksOverride = null
            };
            _context.ExamQuestions.Add(examQuestion);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Question created successfully", questionId = question.Id });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateQuestion(int id, [FromBody] QuestionForTeacherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var question = await _context.Questions
                .Include(q => q.Choices)
                .Include(q => q.ExamQuestions)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound();

            question.QuestionText = dto.QuestionText;
            question.QuestionType = dto.QuestionType;

            // Update choices for MCQ questions
            if (dto.QuestionType.StartsWith("mcq"))
            {
                question.Choices.Clear();

                if (!string.IsNullOrWhiteSpace(dto.OptionA))
                    question.Choices.Add(new Choice { Content = dto.OptionA, IsCorrect = dto.CorrectAnswer == "A" });
                if (!string.IsNullOrWhiteSpace(dto.OptionB))
                    question.Choices.Add(new Choice { Content = dto.OptionB, IsCorrect = dto.CorrectAnswer == "B" });
                if (!string.IsNullOrWhiteSpace(dto.OptionC))
                    question.Choices.Add(new Choice { Content = dto.OptionC, IsCorrect = dto.CorrectAnswer == "C" });
                if (!string.IsNullOrWhiteSpace(dto.OptionD))
                    question.Choices.Add(new Choice { Content = dto.OptionD, IsCorrect = dto.CorrectAnswer == "D" });
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Question updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Question deleted successfully" });
        }
    }
}