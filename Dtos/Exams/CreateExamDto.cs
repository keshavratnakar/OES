using OnlineExamSystem.Dtos.ExamQuestion;

namespace OnlineExamSystem.Dtos.Exams
{
    public class CreateExamDto
    {
        public string Title { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public List<CreateExamQuestionDto> ExamQuestions { get; set; } = new();
    }
}
