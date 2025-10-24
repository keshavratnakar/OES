using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("questions")]
    public class Question
    {
        internal readonly object? Exam;

        public int Id { get; set; }

        [Column("content")] // maps to content column in DB
        public string QuestionText { get; set; } = string.Empty;

        [Column("question_type")] // maps to question_type column in DB
        public string QuestionType { get; set; } = "mcq_single";

        [Column("author_id")]
        public int AuthorId { get; set; }

        [Column("marks")]
        public decimal? Marks { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        public ICollection<Choice>? Choices { get; set; } = new List<Choice>();
        public ICollection<ExamQuestion>? ExamQuestions { get; set; } = new List<ExamQuestion>();
      
    }
}
