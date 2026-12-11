using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace E_Health_Products.Models
{
    public class tbl_employee
    {
       

        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please Enter Username..")]
        [Display(Name = "UserName")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Please Enter Password...")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Pwd { get; set; }

        [Required(ErrorMessage = "Please Enter the Confirm Password...")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Pwd")]
        public string Confirmpwd { get; set; }

        [Required(ErrorMessage = "Please Enter Email...")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Please Enter Country..")]
        [Display(Name = "Country")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Please Enter State..")]
        [Display(Name = "State")]
        public string State { get; set; }

        [Required(ErrorMessage = "Please Enter City..")]
        [Display(Name = "City")]
        public string City { get; set; }
        [Required(ErrorMessage = "Please Enter Address1..")]
        [Display(Name = "Address1")]
        public string Address1 { get; set; }
        [Required(ErrorMessage = "Please Enter Address2..")]
        [Display(Name = "Address2")]
        public string Address2 { get; set; }
        [Required(ErrorMessage = "Please Enter MobileNo..")]
        [Display(Name = "MobileNo")]
        public string MobileNo { get; set; }
        [Required(ErrorMessage = "Please Enter Postalcode..")]
        [Display(Name = "PinCode")]
        public string Postalcode { get; set; }
        [Required(ErrorMessage = "Select the Gender...")]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Select the Marital Status...")]
        [Display(Name = "Marital Status")]
        public string MaritalStatus { get; set; }

        [Display(Name = "Profile Image")]
        public string ImageFile { get; set; }

        [Display(Name = "Document File")]
        public string Docfile { get; set; }
        public string Docfile1 { get; set; }
        [NotMapped]
        public IFormFile ImageFileUpload { get; set; }

        [NotMapped]
        public IFormFile DocfileUpload { get; set; }

        public List<SelectListItem> countries { get; internal set; }
        public List<SelectListItem> states { get; internal set; }
        public List<SelectListItem> Cities { get; internal set; }
        public bool IsBillingSame { get; set; }
        public bool IsDefault { get; set; }
    }
}
