using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;

using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Text.RegularExpressions;
using System.Net.Mail; 

namespace LMS_Library_Management_System_.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=online_library;Integrated Security=True;");
      
        public ActionResult index()
        {
            string query = "select * from tbl_branch order by branch_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1 = dt;
            
            return View();
        }

        [HttpPost]
        public ActionResult addContact(string fname, string lname, string email, long? num, string subject, string course, string message)
        {
            string query = $"insert into tbl_contactUs values('{fname}','{lname}','{email}',{num},'{subject}','{course}','{message}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                return Content("<script>alert('contact details Added');location.href='/Home/Index'</script>");
            }
            else
            {
                return Content("<script>alert('Contact Not Added');location.href='/Home/adddetails'</script>");
            }
        }

        public ActionResult Login()
        {
            return View();
        }
        public ActionResult SignUp()
        {
            string query = $"select * from tbl_branch order by branch_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.data = dt;
            return View();
      
        }



        [HttpPost]
        public ActionResult regdata(string fname, long? num, string address, string dob, string email, string passwd, HttpPostedFileBase pic,long? branch)
        {
            
            string query = $"insert into Register values('{fname}','{email}','{passwd}',{num},'{pic.FileName}','{address}','{dob}','{DateTime.Now.ToString("yyyy-MM-dd")}','0',{branch})";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                pic.SaveAs(Server.MapPath("/Content/User/" + pic.FileName));
                return Content("<script>alert('Deatils added');location.href='/home/signup'</script>");
            }
            else
            {
                return Content("<script>alert('Branch not added');location.href='/home/signup'</script>");
            }

        }





        [HttpPost]
        public ActionResult adminsign(string Id,string passwd)
        {
            if (Id.Equals("Rajendra") && passwd.Equals("246"))
            {
                Session["admin"] = Id;

                return Content("<script>alert('welcome');location.href='/admin/dashbord'</script>");
            }
            else
            {
              return   Content("<script>alert('Invalid Id or Password');location.href='/home/login'</script>");
            }
        }
        public ActionResult issuebook()
        {
            return View();
        }
        [HttpPost]
        public ActionResult signin(string email, string password)
        {

            string query = $"select * from Register where email='{email}' and password='{password}'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToInt32(dt.Rows[0]["status"]) == 1)
                {
                    Session["full_name"] = dt.Rows[0]["full_name"];
                    Session["password"] = dt.Rows[0]["password"];
                    Session["user_id"] = dt.Rows[0]["user_id"];
                    Session["email"] = dt.Rows[0]["email"];
                    Session["date_of_birth"] = dt.Rows[0]["date_of_birth"];
                    Session["phone_number"] = dt.Rows[0]["phone_number"];
                    Session["registration_date"] = dt.Rows[0]["registration_date"];
                    Session["branch"] = dt.Rows[0]["branch"];
                                  
                    Session["address"] = dt.Rows[0]["address"];
                    Session["pic"] = dt.Rows[0]["pic"];
                  
                    return Content("<script>alert('Welcome');location.href='/Student/Dashboard'</script>");

                }
                else
                {
                    return Content("<script>alert('You are not authorize by admin');location.href='/home/login'</script>");
                }

            }
            else
            {
                return Content("<script>alert('Invalid Id or Password');location.href='/Home/index'</script>");
            }
        }
        public ActionResult logout()
        {
            Session.Remove("admin");
            return Content("<script>alert('Logged out');location.href='/home/index      '</script>");
        }
       
}
}