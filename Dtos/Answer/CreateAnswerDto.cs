using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Dtos.Answer
{
    public class CreateAnswerDto
    {
        [Required]
        public int AttemptId { get; set; }

        [Required]
        public int? QuestionId { get; set; }
        public string? AnswerText { get; set; }
        public List<int>? SelectedChoiceIds { get; set; }
    }
}
