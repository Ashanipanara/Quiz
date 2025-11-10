using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class UserLoginModel
    {

        public int UserID { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
    }
}
