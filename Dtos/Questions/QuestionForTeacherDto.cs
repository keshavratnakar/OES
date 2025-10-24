namespace OnlineExamSystem.Dtos.Questions
{
    public class QuestionForTeacherDto
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public string QuestionType { get; set; } = "mcq_single";

        public int AuthorId { get; set; }
        public decimal? Marks { get; set; }
    }
}
