using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobAPPLICATION_PROJECT.Models
{
    public class Login
    {
        public int LoginId { get; set; }
        public int UserId { get; set; }
        [Required(ErrorMessage="Username id Required")]
        public string Username { get; set; }
        [Required(ErrorMessage ="Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}