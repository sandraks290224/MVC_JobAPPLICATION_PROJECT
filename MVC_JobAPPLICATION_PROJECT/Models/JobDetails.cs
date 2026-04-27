using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobAPPLICATION_PROJECT.Models
{
    public class JobDetails
    {
        public int JobId { get; set; }
        public int UserId { get; set; }

        [Required(ErrorMessage ="company name is Required")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage ="Job role is required")]
        public string Role { get; set; }

        [Required(ErrorMessage ="salary is required")]
        public string Salary { get; set; }
        [Required(ErrorMessage ="Location is required")]
        public string Location { get; set; }
        [Required(ErrorMessage ="Description is required")]
        public string Description { get; set; }
    }
}