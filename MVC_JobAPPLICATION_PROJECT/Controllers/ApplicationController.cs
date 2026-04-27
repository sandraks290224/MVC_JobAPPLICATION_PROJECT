using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using MVC_JobAPPLICATION_PROJECT.Models;
using System.IO;

namespace MVC_JobAPPLICATION_PROJECT.Controllers
{
    public class ApplicationController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        SqlConnection con;
        public ApplicationController()
        {
            con = new SqlConnection(cs);
        }
        // GET: Application
        public ActionResult Apply(int id)
        {
            Application a = new Application();
            a.JobId = id;
            return View(a);
        }
        [HttpPost]
        public ActionResult Apply(Application a,HttpPostedFileBase file)
        {
            string filename = Path.GetFileName(file.FileName);
            string path = Path.Combine(Server.MapPath("~/Resume/"), filename);
            file.SaveAs(path);

            SqlCommand cmd = new SqlCommand("sp_ApplyJob", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@JobId", a.JobId);
            cmd.Parameters.AddWithValue("@UserId", a.UserId);
            cmd.Parameters.AddWithValue("@ApplicantName", a.ApplicantName);
            cmd.Parameters.AddWithValue("@Email", a.Email);
            cmd.Parameters.AddWithValue("@Phone", a.Phone);
            cmd.Parameters.AddWithValue("@Resume", filename);
            cmd.Parameters.AddWithValue("@Status", "Applied");

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("ApplicationList");
        }
        public ActionResult ApplicationList()
        {
            List<Application> list = new List<Application>();

            SqlCommand cmd = new SqlCommand("sp_ViewApplications", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach(DataRow dr in dt.Rows)
            {
                list.Add(new Application
                {
                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                    ApplicantName = dr["ApplicantName"].ToString(),
                    Email = dr["Email"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    Resume = dr["Resume"].ToString()
                });
            }
            return View(list);

        }
        [HttpGet]
        public ActionResult Delete(int id)
        {
            SqlCommand cmd = new SqlCommand("sp_DelecteApplication", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ApplicationId", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("ApplicationList");
            // return RedirectToAction("ViewJobs", "Job");
            //return RedirectToAction("ViewJobs" );

        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Applicatn_tab WHERE ApplicationId=@ApplicationId", con);
            cmd.Parameters.AddWithValue("@ApplicationId",id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            Application m = new Application();
            if (dt.Rows.Count > 0)
            {
                m.ApplicationId = Convert.ToInt32(dt.Rows[0]["ApplicationId"]);
                m.JobId = Convert.ToInt32(dt.Rows[0]["JobId"]);
                m.ApplicantName = dt.Rows[0]["ApplicantName"].ToString();
                m.Email = dt.Rows[0]["Email"].ToString();
                m.Phone = dt.Rows[0]["Phone"].ToString();
                


            }
            return View(m);
        }
        [HttpPost]
        public ActionResult Edit(Application m)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateApplication", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("ApplicationId",m.ApplicationId);
            cmd.Parameters.AddWithValue("ApplicantName", m.ApplicantName); 
            cmd.Parameters.AddWithValue("Email", m.Email);
            cmd.Parameters.AddWithValue("Phone", m.Phone);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            //return RedirectToAction("ViewJobs", "Job");
            return RedirectToAction("ApplicationList");

        }
    }
}