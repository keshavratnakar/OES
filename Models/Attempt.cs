using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("attempts")]
    public class Attempt
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Column("exam_id")]
        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        [Column("started_at")]
        public DateTime StartedAt { get; set; }

        [Column("submitted_at")]
        public DateTime? SubmittedAt { get; set; }

        [Column("status")]
        public string Status { get; set; } = "in_progress";

        [Column("score")]
        public decimal? Score { get; set; }
        //public int TotalAnswers { get; set; }
        public ICollection<Answer>? Answers { get; set; } = new List<Answer>();
    }
}
