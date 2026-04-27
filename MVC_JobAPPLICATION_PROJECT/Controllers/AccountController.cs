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
    public class AccountController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
        
      
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(Register r)
        {
            SqlConnection con = new SqlConnection(cs);
            if (ModelState.IsValid)
            {
                SqlCommand cmd = new SqlCommand("sp_Register", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", r.Name);
                cmd.Parameters.AddWithValue("@Email", r.Email);
                cmd.Parameters.AddWithValue("@Phone", r.Phone);
                cmd.Parameters.AddWithValue("@Address", r.Address);
                cmd.Parameters.AddWithValue("@UserType", r.UserType);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Login");
            }
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Login L)
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("sp_LoginCheck", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", L.Username);
            cmd.Parameters.AddWithValue("@Password", L.Password);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                return RedirectToAction("Search", "Job");
            }
            ViewBag.msg = "Invalid Login";
            return View();
        }
    }
   
}