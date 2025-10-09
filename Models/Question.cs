using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("questions")]
    public class Question
    {
        internal readonly object Exam;

        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("author_id")]
        public int? AuthorId { get; set; }

        [Column("content")]
        public string Content { get; set; } = null!;

        [Column("question_type")]
        public string QuestionType { get; set; } = "mcq_single";

        [Column("marks")]
        public decimal Marks { get; set; } = 1m;

        public User? Author { get; set; }
        public ICollection<Choice>? Choices { get; set; }
        public ICollection<ExamQuestion>? ExamQuestions { get; set; }
    }
}
