using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineExamSystem.Models
{
    [Table("answer_choices")]
    public class AnswerChoice
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("answer_id")]
        public int AnswerId { get; set; }
        public Answer? Answer { get; set; } = null;

        [Column("choice_id")]
        public int ChoiceId { get; set; }
        public Choice? Choice { get; set; }= null;
    }
}