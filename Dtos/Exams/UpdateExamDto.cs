using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Dtos.Exams
{
    public class UpdateExamDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(1, 600)]
        public int DurationMinutes { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public string? Status
        {
            get; set;
        }
    }
}
