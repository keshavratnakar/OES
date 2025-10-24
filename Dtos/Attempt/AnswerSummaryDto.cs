namespace OnlineExamSystem.Dtos.Attempt
{
    public class AnswerSummaryDto
    {
        public int Id { get; set; }
        public int? QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public List<int> SelectedChoiceIds { get; set; } = new List<int>();
        public decimal? ScoreAwarded { get; set; }
        public int? GradedBy { get; set; }
        public DateTime? GradedAt { get; set; }
    }
}
