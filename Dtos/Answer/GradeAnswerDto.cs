using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Dtos.Answer
{
    public class GradeAnswerDto
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Score must be a positive number")]
        public decimal ScoreAwarded { get; set; }

        [Required]
        public int GradedBy { get; set; } // Teacher/Grader ID

        // Optional: Feedback from teacher
        public string? Feedback { get; set; }
    }
}
