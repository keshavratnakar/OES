using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("exam_questions")]
    public class ExamQuestion
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("exam_id")]
        public int ExamId { get; set; }

        [Column("question_id")]
        public int QuestionId { get; set; }

        [Column("seq")]
        public int Seq { get; set; }

        [Column("marks_override")]
        public decimal? MarksOverride { get; set; }

        public Exam? Exam { get; set; }
        public Question? Question { get; set; }
    }
}
