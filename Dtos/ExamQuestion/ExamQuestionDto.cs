namespace OnlineExamSystem.Dtos.ExamQuestion
{
    public class ExamQuestionDto
    {
        public int ExamId { get; set; }
        public int QuestionId { get; set; }
        public int Seq { get; set; }
        public decimal? MarksOverride { get; set; }
    }
}
