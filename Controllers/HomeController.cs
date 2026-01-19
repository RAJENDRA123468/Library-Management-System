using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.Mvc;

namespace LMS.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=LMS;Integrated Security=True;");
        // GET: Home
        public ActionResult Index()

        {
            string query = "select * from tbl_batch order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1 = dt;
            
            return View();
        }
        [HttpPost]
        public ActionResult adddetails(string fname, string email, long? num,HttpPostedFileBase file, string Cb, string year, int batch, string pwd)
        {
            string query = $"insert into tbl_student values('{fname}',{num},'{email}','{pwd}','{Cb}','{Cb}','{year}','{file.FileName}',{batch},0,'{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd= new SqlCommand(query,con);  
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                file.SaveAs(Server.MapPath("/Content/profile_pic/" + file.FileName));
                return Content("<script>alert('You have register successfuly. You will recieve confirmation from admin very soon via email');location.href='/Home/Index'</script>");
            }
            else
            {
                return Content("<script>alert('Try again');location.href='/Home/Index'</script>");
            }   
        }

        [HttpPost]
        public ActionResult addContact(string fname,string lname,string email, long? num, string subject, string course, string message)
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
                return Content("<script>alert('Contact Not Added');location.href='/Home/Index'</script>");
            }
        }
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            string query = $"select * from tbl_student where emailid='{email}' and password='{password}'";
            SqlDataAdapter sda = new SqlDataAdapter(query,con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToInt32(dt.Rows[0]["status"])==1)
                {
                    Session["name"] = dt.Rows[0]["name"];
                    Session["email"] = dt.Rows[0]["emailid"];
                    Session["batch"] = dt.Rows[0]["batch"];
                    Session["picture"] = dt.Rows[0]["picture"];
                    return Content("<script>alert('Welcome');location.href='/Student/Dashboard'</script>");
                  
                }
                else
                {
                    return Content("<script>alert('You are not authorize by admin');location.href='/home/index'</script>");
                }
              
            }
            else
            {
                return Content("<script>alert('Invalid Id or Password');location.href='/Home/index'</script>");
            }
        }
       
        public ActionResult Adminlogin()
        {

            return View();
        }
        [HttpPost]
        public ActionResult adminsignin(string email, string password)
        {
            if(email.Equals("prince") && password.Equals("123"))
            {
                Session["admin"] = email;
                return Content("<script>alert('welcome');location.href='/admin/addbatch'</script>");
            }
            else
            {
                return Content("<script>alert('Invalid Id or Password');location.href='/home/adminlogin'</script>");
            }
        }

    }
}