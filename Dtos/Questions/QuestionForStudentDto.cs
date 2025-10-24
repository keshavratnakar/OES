using OnlineExamSystem.Dtos.Choices;

namespace OnlineExamSystem.Dtos.Questions
{
    public class QuestionForStudentDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = "mcq_single";
        public List<ChoiceDto> Choices { get; set; } = new List<ChoiceDto>();
    }
}
