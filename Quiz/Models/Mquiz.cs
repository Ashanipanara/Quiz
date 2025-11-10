using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Mquiz
    {
        public int? QuizID { get; set; }

        [Required(ErrorMessage = "Total Questions is required.")]
        [MaxLength(100, ErrorMessage = "Total Questions cannot exceed 100 characters.")]
        public string QuizName { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
         public DateTime QuizDate { get; set; }

        [Required(ErrorMessage = "TotalQuestions is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Total Questions must be greater than 0.")]
        public int TotalQuestions { get; set; }

        //[Required(ErrorMessage = "User ID is required.")]
        //[RegularExpression(@"^\d+$", ErrorMessage = "User ID must be numeric.")]
        //public string UserID { get; set; }
        //public string? UserName { get;  set; }
        //public string? QuestionText { get;  set; }
    }
    public class QuizDropDownModel
    {
        public int QuizID { get; set; }
        public string QuizName { get; set; }
    }
}
