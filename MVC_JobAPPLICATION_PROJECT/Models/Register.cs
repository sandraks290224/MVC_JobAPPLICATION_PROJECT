using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobAPPLICATION_PROJECT.Models
{
    public class Register
    {
        public int RegisterId { get; set; }
        [Required(ErrorMessage="Name is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress(ErrorMessage ="Enter valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Enter Valid Phone Number")]
        [StringLength(10,ErrorMessage ="Phone Must be 10 digit number")]
        public string Phone { get; set; }
        [Required(ErrorMessage ="Address Is Required")]
        public string Address { get; set; }
        [Required(ErrorMessage ="Please Select UserType")]
        public string UserType { get; set; }
    }
}