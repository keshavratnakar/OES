using System;

namespace OnlineExamSystem.Dtos.Attempt
{
    public class AttemptDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public int ExamId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Status { get; set; } = "in_progress";
        public decimal? Score { get; set; }
        public int TotalAnswers { get; set; }

        // Optional nested info (for showing details)
        public string? ExamTitle { get; set; }
    }
}
