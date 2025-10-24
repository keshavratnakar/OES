namespace OnlineExamSystem.Dtos.ExamQuestion
{
    public class CreateExamQuestionDto
    {
        public int AuthorId { get; set; }
        public int QuestionId { get; set; }
        public int Seq { get; set; }
        public decimal? MarksOverride { get; set; }
    }
}
