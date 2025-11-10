using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Mquestion
    
    {
        public int? QuestionID { get; set; }

        [Required(ErrorMessage = "Question text is required.")]
        [MaxLength(100, ErrorMessage = "Question text cannot exceed 100 characters.")]
        public string QuestionText { get; set; }

        [Required(ErrorMessage = "Option A is required.")]
        [MaxLength(100, ErrorMessage = "Option A cannot exceed 100 characters.")]
        public string OptionA { get; set; }

        [Required(ErrorMessage = "Option B is required.")]
        [MaxLength(100, ErrorMessage = "Option B cannot exceed 100 characters.")]
        public string OptionB { get; set; }

        [Required(ErrorMessage = "Option C is required.")]
        [MaxLength(100, ErrorMessage = "Option C cannot exceed 100 characters.")]
        public string OptionC { get; set; }

        [Required(ErrorMessage = "Option D is required.")]
        [MaxLength(100, ErrorMessage = "Option D cannot exceed 100 characters.")]
        public string OptionD { get; set; }


        [Required(ErrorMessage = "QuestionLevel ID is required.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "QuestionLevel ID must be numeric.")]
        public int QuestionLevelID { get; set; } // Change to enum if needed

        [Required(ErrorMessage = "Correct option is required.")]
        //[CorrectOptionValidation]
        public string CorrectOption { get; set; }

        [Required(ErrorMessage = "Question mark is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Question mark must be a positive number.")]
        public int QuestionMark { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "User ID must be numeric.")]
        public int UserID { get; set; }
    }
    public class QuestionDropDownModel
    {
        public int QuestionID { get; set; }
        public string QuestionText { get; set; }
    }
}

