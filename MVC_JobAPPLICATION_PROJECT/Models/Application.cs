using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobAPPLICATION_PROJECT.Models
{
    public class Application
    {
        public int ApplicationId { get; set; }

        public int JobId { get; set; }
        public int UserId { get; set; }
        [Required(ErrorMessage ="Applicant name is required")]
        public string ApplicantName { get; set; }
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress(ErrorMessage ="Enter valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Phone number is required")]
        public string Phone { get; set; }
        public string Resume { get; set; }
        public string Status { get; set; }
    }
}