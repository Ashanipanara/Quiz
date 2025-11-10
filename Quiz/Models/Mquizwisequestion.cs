using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Mquizwisequestion
    {
        public int? QuizWiseQuestionsID { get; set; }

        [Required(ErrorMessage = " QuizName is required.")]
        public string QuizName { get; set; }

        [Required(ErrorMessage = " QuestionText is required.")]
        public string QuestionText { get; set; }

        [Required(ErrorMessage = " UserName is required.")]

        public string UserName { get; set; }

    }
}
