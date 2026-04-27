using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobAPPLICATION_PROJECT.Models
{
    public class User
    {
        public int UserId { get; set; }
        public int RegisterId { get; set; }
        [Required(ErrorMessage="Username is Required")]
        public string Username { get; set; }
        [Required(ErrorMessage ="Role is Required")]
        public string Role { get; set; }
    }
}