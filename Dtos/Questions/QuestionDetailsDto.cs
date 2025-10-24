using OnlineExamSystem.Dtos.Choices;

namespace OnlineExamSystem.Dtos.Questions
{
    public class QuestionDetailsDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = "mcq_single";
        public int AuthorId { get; set; }
        public decimal? Marks { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ChoiceDto> Choices { get; set; } = new List<ChoiceDto>();
        public List<int> ExamIds { get; set; } = new List<int>();
        public List<string> ExamTitles { get; set; } = new List<string>();
    }
}
