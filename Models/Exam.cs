using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
   
        [Table("exams")]
        public class Exam
        {
            [Key]
            [Column("id")]
            public int Id { get; set; }

            [Column("title")]
            public string Title { get; set; } = string.Empty;
        [Column("description")]
        public string? Description { get; set; }

        [Column("duration_minutes")]
            public int DurationMinutes { get; set; }

            [Column("start_time")]
            public DateTime? StartTime { get; set; }

            [Column("end_time")]
            public DateTime? EndTime { get; set; }

      

        public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
            public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
    }
    
}
