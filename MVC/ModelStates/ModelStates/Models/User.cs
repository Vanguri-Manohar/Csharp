using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace ModelStates.Models
{
    public class User
    {   
        [Required(ErrorMessage ="First Name is Required")]
        [Display(Name ="First Name")]
        [StringLength(20,ErrorMessage ="Cannot be more than 20 chars")]
        public string Fname { get; set; }

        [DisplayName("Last Name")]
        public string Lname { get; set; }

        [DisplayName("User Age")]
        [Range(21,45,ErrorMessage ="Age has to be between 21 and 45 only")]
        public int age { get; set; }

        [Required(ErrorMessage ="Please Enter your email")]
        [DisplayName("Email")]
        [EmailAddress]
        public string email { get; set; }



        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Invalid phone number format")]
        public string phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address is too long")]
        public string Address { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [PasswordPropertyText]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

       
        public string cfpwd { get; set; }

        [DataType(DataType.Date)]
        public DateTime dt { get; set; }

    }
}