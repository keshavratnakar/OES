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
            public string Title { get; set; } = null!;

            [Column("description")]
            public string? Description { get; set; }

            [Column("duration_minutes")]
            public int DurationMinutes { get; set; }

            [Column("start_time")]
            public DateTime? StartTime { get; set; }

            [Column("end_time")]
            public DateTime? EndTime { get; set; }

            [Column("created_by")]
            public int? CreatedById { get; set; }

            [Column("is_published")]
            public bool IsPublished { get; set; } = false;

            public User? CreatedBy { get; set; }
            public ICollection<ExamQuestion>? ExamQuestions { get; set; }
        }
    
}
