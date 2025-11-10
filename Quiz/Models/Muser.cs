using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Muser
    {
        public int? UserID { get; set; }

        [Required(ErrorMessage = "UserName is required")]
        //[MaxLength(100, ErrorMessage = "UserName cannot exceed 100 characters")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        //[MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        
        public string Password { get; set; }

        [Required(ErrorMessage = "Email is required")]
        //[EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        
            
        //[MaxLength(15, ErrorMessage = "Mobile number cannot exceed 15 characters")]
        public string Mobile { get; set; }

        
       public bool IsAdmin { get; set; }
       
        public bool IsActive { get; set; }
    }
    public class UserDropDownModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
    }
}
