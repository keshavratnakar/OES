using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("answers")]
    public class Answer
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("attempt_id")]
        public int AttemptId { get; set; }
        public Attempt Attempt { get; set; } = null!;

        [Column("question_id")]
        public int? QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        [Column("answer_text")]
        public string? AnswerText { get; set; }

        [Column("score_awarded")]
        public decimal? ScoreAwarded { get; set; }

        [Column("graded_by")]
        public int? GradedBy { get; set; }

        [Column("graded_at")]
        public DateTime? GradedAt { get; set; }
        public ICollection<AnswerChoice> AnswerChoices { get; set; } = new List<AnswerChoice>();
    }
}
