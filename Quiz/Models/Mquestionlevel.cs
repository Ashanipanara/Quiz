using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Mquestionlevel
    {
        public int? QuestionLevelID { get; set; }

        [Required(ErrorMessage = "Question level is required.")]
        //[MaxLength(100, ErrorMessage = "QuestionLevel cannot exceed 100 characters.")]
        public string QuestionLevel { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        
        public int UserID { get; set; }
    }
    public class QuestionLevelDropDownModel
    {
        public int QuestionLevelID { get; set; }
        public string QuestionLevel { get; set; }
    }

}
