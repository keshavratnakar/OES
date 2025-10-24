namespace OnlineExamSystem.Dtos.Answer
{
    public class AnswerDto
    {
        public int Id { get; set; }
        public int AttemptId { get; set; }
        public int? QuestionId { get; set; }

        // For MCQ questions - selected choice IDs
        public List<int> SelectedChoiceIds { get; set; } = new List<int>();
        public string? AnswerText { get; set; }
        public decimal? ScoreAwarded { get; set; }
        public int? GradedBy { get; set; }
        public DateTime? GradedAt { get; set; }
    }
}
