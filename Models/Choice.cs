using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("choices")]
    public class Choice
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("question_id")]
        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("is_correct")]
        public bool IsCorrect { get; set; }
    }
}
