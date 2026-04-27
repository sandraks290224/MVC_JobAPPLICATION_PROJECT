using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using MVC_JobAPPLICATION_PROJECT.Models;

namespace MVC_JobAPPLICATION_PROJECT.Controllers
{
    public class JobController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        SqlConnection con ;
        public JobController()
        {
            con = new SqlConnection(cs);
        }
        // GET: Job
        public ActionResult AddJob()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddJob(JobDetails j)
        {
            SqlCommand cmd = new SqlCommand("sp_AddJob", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", j.UserId);
            cmd.Parameters.AddWithValue("@CompanyName", j.CompanyName);
            cmd.Parameters.AddWithValue("@Role", j.Role);
            cmd.Parameters.AddWithValue("@Salary", j.Salary);
            cmd.Parameters.AddWithValue("@Location", j.Location);
            cmd.Parameters.AddWithValue("@Description", j.Description);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("ViewJobs");
        }
        public ActionResult ViewJobs()
        {
            List<JobDetails> jobs = new List<JobDetails>();

            SqlCommand cmd = new SqlCommand("sp_ViewJobs", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach(DataRow dr in dt.Rows)
            {
                jobs.Add(new JobDetails
                {
                    JobId = Convert.ToInt32(dr["JobId"]),
                    CompanyName = dr["CompanyName"].ToString(),
                    Role=dr["Role"].ToString(),
                    Salary=dr["Salary"].ToString(),
                    Location=dr["Location"].ToString(),
                    Description=dr["Description"].ToString()

                }) ;
            }
            return View(jobs);
        }
        public ActionResult Search()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Search(String role,String salary)
        {
            List<JobDetails> jobs = new List<JobDetails>();

            SqlCommand cmd = new SqlCommand("sp_SearchJobs", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Role", role);
            cmd.Parameters.AddWithValue("@Salary", salary);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach(DataRow dr in dt.Rows)
            {
                jobs.Add(new JobDetails
                {
                    JobId = Convert.ToInt32(dr["JobId"]),
                    CompanyName = dr["CompanyName"].ToString(),
                    Role = dr["Role"].ToString(),
                    Salary = dr["Salary"].ToString(),
                    Location = dr["Location"].ToString(),
                    Description = dr["Description"].ToString()
                }) ;
            }
            return View("ViewJobs", jobs);

        }
    }
}