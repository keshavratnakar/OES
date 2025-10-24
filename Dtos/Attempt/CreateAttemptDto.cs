using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Dtos.Attempt
{
    public class CreateAttemptDto
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int ExamId { get; set; }
    }
}
