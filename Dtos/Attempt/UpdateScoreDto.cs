using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Dtos.Attempt
{
    public class UpdateScoreDto
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Score must be a positive number")]
        public decimal Score { get; set; }
    }
}
