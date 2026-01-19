using System;
<<<<<<< HEAD
using System.Collections;
=======
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
<<<<<<< HEAD
using System.Security.Policy;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace LMS_Library_Management_System_.Controllers
{
    public class StudentController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=online_library;Integrated Security=True;");
        // GET: Student
        public ActionResult Dashboard(long? returnb)
        {
            
            string query1 = $"select count(publication_id)  from publication  ";
            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            ViewBag.data1 = dt1;
            
            string query3 = $"select count(stock_id) from tbl_bookStocks";
            SqlDataAdapter sda3 = new SqlDataAdapter(query3, con);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            ViewBag.data3 = dt3;
            string query4 = $"select COUNT(*) from Register";
            SqlDataAdapter sda4 = new SqlDataAdapter(query4, con);
            DataTable dt4 = new DataTable();
            sda4.Fill(dt4);
            ViewBag.data4 = dt4;

            /*int branchid = Convert.ToInt32(Session["branch_name"]);
            string query5 = $"select * from tbl_bookStocks left join tbl_issuebook on tbl_bookStocks.stock_id = issue_id where branch_id={branchid} order by tbl_bookStocks.stock_id desc";
            SqlDataAdapter sda5 = new SqlDataAdapter(query5, con);
            DataTable dt5 = new DataTable();
            sda5.Fill(dt5);
            ViewBag.data5 = dt5;*/
             
             string query5 = $"select COUNT(issue_id) from tbl_issuebook";
             SqlDataAdapter sda5 = new SqlDataAdapter(query5, con);
             DataTable dt5 = new DataTable();
             sda5.Fill(dt5);
             ViewBag.data5 = dt5;

            return View();

        }
        public ActionResult book(long? bookid)
        {
            int branchid= Convert.ToInt32(Session["branch"]);
            if (bookid.HasValue)
            {
                string query = $"select * from tbl_bookStocks  where branch_id={branchid} order by stock_id desc";
                SqlDataAdapter sda3 = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda3.Fill(dt);
                ViewBag.data = dt;

                return View();
            }
            else
            {
                Session.RemoveAll();
                return Content("<script>alert('Please select a book');location.href='/student/dashboard'</script>");
            }
         
            
           
        }
        public ActionResult issuebook(long? issue_id)
        {

            int branchid = Convert.ToInt32(Session["branch"]);
            if (issue_id.HasValue)
            {
                string query1 = $" select * from tbl_issuebook where stock_id={issue_id} order by  stock_id desc";
                SqlDataAdapter sda4 = new SqlDataAdapter(query1, con);
                DataTable dt1 = new DataTable();
                sda4.Fill(dt1);
                ViewBag.data = dt1;
                return View();
                /* string query = $" SELECT issue_id,user_id,book_id,category,Bpic ,pages,language,return_due_date FROM tbl_BookStocks INNER JOIN tbl_issuebook ON tbl_BookStocks.stock_id = tbl_issuebook.stock_id";
                  SqlDataAdapter sda3 = new SqlDataAdapter(query, con);
                  DataTable dt = new DataTable();
                  sda3.Fill(dt);
                  ViewBag.data = dt;
                  return View();*/
            }
            else
            {
                Session.RemoveAll();
                return Content("<script>alert('Please issue a book');location.href='/student/dashboard'</script>");
            }
            /*  string query1 = $" select * from tbl_bookStocks order by  stock_id desc";
              SqlDataAdapter sda4 = new SqlDataAdapter(query1, con);
              DataTable dt1 = new DataTable();
              sda4.Fill(dt1);
              ViewBag.data1 = dt1;
              return View();*/
        }
        public ActionResult issuedetails()
        {
            string query = "select * from tbl_bookStocks order by stock_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1 = dt;
            string query1 = "select * from Register order by user_id desc";
            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            ViewBag.table2 = dt1;

            return View();
        }

        [HttpPost]

        public ActionResult issuedetailss(long? user_id, long? book_id, string duedate, string issuedate)
        {
            string query = $"insert into tbl_issuebook values({user_id},{book_id},'{issuedate}','{duedate}','Issued')";
=======
using System.Web;
using System.Web.Mvc;

namespace LMS.Controllers
{
    public class StudentController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=LMS;Integrated Security=True;");
        // GET: Student
        
        public ActionResult Dashboard()

        {

            return View();
        }
        public ActionResult Courses()
        {
            string query = "select * from tbl_category order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable(); 
            sda.Fill(dt);
            ViewBag.cat=dt;
            return View();
        }
        public ActionResult SoftwareKit()
        {
            return View();
        }
       public  ActionResult Task()
        {
            int batchid = Convert.ToInt32(Session["batch"]);
            string query = $"select * from tbl_saveAssignment  left join tbl_submittedtask on tbl_saveAssignment.sr = taskno where batch={batchid} order by tbl_saveAssignment.sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.task = dt;
            return View();
        }
        [HttpPost]
        public ActionResult submittask(int? taskno, string email, HttpPostedFileBase taskfile)
        {
            string query = $"insert into tbl_submittedtask values({taskno},'{email}','{taskfile.FileName}','{DateTime.Now.ToString("yyyy-MM-dd")}',0,'')";
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
<<<<<<< HEAD

                return Content("<script>alert('Issue Books');location.href='/student/dashboard'</script>");
            }
            else
            {
                return Content("<script>alert(' Not Issue Books');location.href='/student/dashboard'</script>");
            }
        }

       
      
        public ActionResult returnbook()
        {
            string query = $" select * from tbl_issuebook order by issue_id desc";
            SqlDataAdapter sda3 = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda3.Fill(dt);
            ViewBag.data = dt;
           
            return View();

        }
        public ActionResult returnbookss(long? issue_id)
        {
            string query = $"insert into ReturnBook values({issue_id},'{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {

                return Content("<script>alert('Book Return Successfully');location.href='/student/Dashboard'</script>");
            }
            else
            {
                return Content("<script>alert(' Not Return Book');location.href='/student/returnbook'</script>");
            }

        }
       
        public ActionResult Changepass()
        {
            return View();
        }
        [HttpPost]
        public ActionResult changepasss(string opasswd, string npasswd, string cpasswd)
        {
            if (npasswd.Equals(cpasswd))
            {

                string query = $"update Register set password='{npasswd}' where  password='{opasswd}'";
=======
                taskfile.SaveAs(Server.MapPath("/Content/answerfile/" + taskfile.FileName));
                return Content("<script>alert('File Uploaded successfully');location.href='/student/task'</script>");
            }
            else
            {
                return Content("<script>alert('File not submitted');location.href='/student/task'</script>");
            }
            //return Content(taskno + email + taskfile);
        }
      
       public ActionResult Notes()
        {
            string batch = Session["batch"].ToString();
            string query = $"select * from tbl_notes where batch={batch} order by Sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            ViewBag.notes = dt;
            return View();
        }
        public ActionResult VideoLecture(long? catid)
        {
            if (catid.HasValue)
            {
                int batchid = Convert.ToInt32(Session["batch"]);
                string query = $"select * from tbl_video where batch={batchid} and category={catid} order by sr";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                ViewBag.video = dt;
                return View();
            }
            else
            {
                Session.RemoveAll();
                return Content("<script>alert('Please select video category');location.href='/student/courses'</script>");
            }
        
        
           
        }
        public ActionResult ChangePassword()
        {
            return View();
        }
        public ActionResult logout()
        {
            Session.RemoveAll();
            return Content("<script>location.href='/home/index'</script>");
        }
        [HttpPost]
        public ActionResult changepass(string opasswd, string npasswd, string cpasswd)
        {
            if (npasswd.Equals(cpasswd))
            {
                string email = Session["email"].ToString();
                string query = $"update tbl_student set password='{npasswd}' where emailid='{email}'and password='{opasswd}'";
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                con.Close();
                if (result > 0)
                {
                    Session.RemoveAll();
                    return Content("<script>alert('Password Updated');location.href='/home/index'</script>");
                }
                else
                {
                    return Content("<script>alert('Not change. Old password not matched');location.href='/student/changepasspassword'</script>");
                }
            }
            else
            {
                return Content("<script>alert('New password and confirm password should match');location.href='/student/changepasspassword'</script>");
            }
        }
<<<<<<< HEAD
       /* public ActionResult returnb(long? issue_id)
         {

                 string query = $"DELETE FROM tbl_issuebook WHERE issue_id={issue_id}";
                 SqlCommand cmd = new SqlCommand(query, con);
                 con.Open();
                 int r = cmd.ExecuteNonQuery();
                 con.Close();
                 return Content("<script>alert('Book Return Successful');location.href='/student/dashboard'</script>");


         }*/

        public ActionResult returnbb()
        {
            string query = $" select * from tbl_issuebook order by sr desc";
            SqlDataAdapter sda3 = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda3.Fill(dt);
            ViewBag.data = dt;
            return View();
        }
        public ActionResult plenty()
        {
            string query = $" select * from plenty order by fine_id desc";
            SqlDataAdapter sda3 = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda3.Fill(dt);
            ViewBag.data = dt;
            return View();
        }
}
    } 
       
    
=======
    }
    
}
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
