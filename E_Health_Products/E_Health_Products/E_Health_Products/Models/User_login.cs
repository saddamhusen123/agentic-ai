using System.ComponentModel.DataAnnotations;

namespace E_Health_Products.Models
{
    public class User_login
    {
        [Required(ErrorMessage = "Please Enter Email...")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Enter Password...")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
