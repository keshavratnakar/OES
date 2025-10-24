namespace OnlineExamSystem.Dtos.Attempt
{
    public class AttemptDetailsDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public int ExamId { get; set; }
        public string? ExamTitle { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public string Status { get; set; } = "in_progress";
        public decimal? Score { get; set; }
        public List<AnswerSummaryDto> Answers { get; set; } = new List<AnswerSummaryDto>();

    }
}
