using System;
using System.Collections.Generic;
<<<<<<< HEAD
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.WebPages;

namespace LMS_Library_Management_System_.Controllers
{
    public class AdminController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=online_library;Integrated Security=True;");
        // GET: Admin

        public ActionResult Dashbord()
        {

            string query = "select * from tbl_branch order by branch_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1 = dt;


            return View();
        }
        [HttpPost]
        public ActionResult addbranch(string branch)
        {
            string query = $"insert into tbl_branch values('{branch}')";
=======
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using System.Web.WebPages;

namespace LMS.Controllers
{
    public class AdminController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=LMS;Integrated Security=True;");
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AddBatch()
        {
            //select all data from tbl_batch
            string query = "select * from tbl_batch order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            // transfer data of View page
            ViewBag.data = dt;
            return View();
        }
        [HttpPost]
        public ActionResult SaveBatch(string txt_class)
        {
            SqlConnection con=new SqlConnection("Data Source=LAPTOP-2C60GRD3\\SQLEXPRESS;Initial Catalog=LMS;Integrated Security=True;");
            string query = $"insert into tbl_batch values('{txt_class}',1)";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
          if(result > 0) 
                {
                return Content("<script>alert('Batches Added');location.href='/admin/addbatch'</script>");
                }
            else
            {
                return Content("<script>alert('Batches Not Added');location.href='/admin/addbatch'</script>");
            }
        }
        public ActionResult AddVideoCategory()
        {
            string query = "select * from tbl_category order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            // transfer data of View page
            ViewBag.data = dt;
            return View();
        }
        [HttpPost]
       /* public ActionResult addvideo(string txt_category, string file_thumbnail,string category_date)
        {
            string query = $"insert into tbl_category values('{txt_category}','{file_thumbnail}','{category_date}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                return Content("<script>alert('Category Added');location.href='/admin/addvideo'</script>");
            }
            else
            {
                return Content("<script>alert('Category Not Added');location.href='/admin/addvideo'</script>");
            }
        }
       */
       public  ActionResult addvideocategory(string txt_category,HttpPostedFileBase file_thumbnail )
        {
            string query = $"insert into tbl_category values('{txt_category}','{file_thumbnail.FileName}','{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                file_thumbnail.SaveAs(Server.MapPath("/Content/catpic/"+ file_thumbnail.FileName));
                return Content("<script>alert('Video Category Added');location.href='/admin/addvideocategory'</script>");
            }
            else
            {
                return Content("<script>alert('Video Category Not Added');location.href='/admin/addvideocategory'</script>");
            }
        }
        public ActionResult VideoSubmission()
            {
            //select batch & select categories
            string query = "select * from tbl_batch"; 
            SqlDataAdapter sda = new SqlDataAdapter(query,con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            //select data from video category
            string command = "select * from tbl_category order by sr desc";
            SqlDataAdapter adapter = new SqlDataAdapter(command,con);
            DataTable table2  = new DataTable();
            adapter.Fill(table2);
            // select
            string vcommand = "select * from tbl_video order by sr desc";
            SqlDataAdapter vda = new SqlDataAdapter(vcommand, con);
            DataTable data = new DataTable();
            vda.Fill(data);
            ViewBag.table1 = dt;
            ViewBag.table2 = table2;
            ViewBag.data = data;
            return View();
        }
        [HttpPost]
        public ActionResult savevideo(string txt_title, int ddl_batch, int ddl_category, string txt_desc, string txt_link, HttpPostedFileBase file_thumbnail)
        {
            string query = $"insert into tbl_video values('{txt_title}',{ddl_batch},{ddl_category},'{txt_desc}','{txt_link}','{file_thumbnail.FileName}','{DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}')";
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
<<<<<<< HEAD
                return Content("<script>alert('Branch added');location.href='/admin/dashbord'</script>");
            }
            else
            {
                return Content("<script>alert('Branch not added');location.href='/admin/dashbord'</script>");
            }

        }

        public ActionResult publication()
        {
            string query = $"select * from publication order by publication_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table2 = dt;
            return View();
        }
        [HttpPost]
        public ActionResult addpublication(string Aname, HttpPostedFileBase Apic)
        {
            string query = $"insert into publication values('{Aname}','{Apic.FileName}','{DateTime.Now.ToString("yyyy-MM-dd")}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                Apic.SaveAs(Server.MapPath("/Content/AuthorPic/" + Apic.FileName));
                return Content("<script>alert('Publication added');location.href='/admin/publication'</script>");
            }
            else
            {
                return Content("<script>alert('Publication Not added');location.href='/admin/publication'</script>");
            }
        }
        public ActionResult BookStocks()
        {
            string query = "select * from tbl_branch order by branch_id  desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table2 = dt;
            string query1 = $"select *from publication order by publication_id desc";
            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            ViewBag.table1 = dt1;
            string query2 = $"select * from tbl_bookStocks order by stock_id desc";
            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ViewBag.table3 = dt2;
            return View();
        }
        [HttpPost]
        public ActionResult bookstock(long? BID, long? branch, long? Aname, string bcat, long? Bq, string badddate, HttpPostedFileBase Pic, string lang, long? page, string Disc)
        {
            string query = $"insert into tbl_bookStocks values('{bcat}',{Bq},'{Pic.FileName}',{Aname},{branch},{page},'{lang}','{Disc}','{badddate}',{BID})";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                Pic.SaveAs(Server.MapPath("/Content/BookPhotos/" + Pic.FileName));
                return Content("<script>alert('Book Stocks added');location.href='/admin/BookStocks'</script>");
            }
            else
            {
                return Content("<script>alert('Book Stocks Not added');location.href='/admin/BookStocks'</script>");
            }
        }

        public ActionResult managestudent()
        {
            string query = $"select * from Register order by user_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.data = dt;
            return View();
        }
        public ActionResult issuebook()
        {
            string query = $"select * from tbl_issuebook order by issue_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.data = dt;
            return View();
        }


       
        /*
        [HttpPost]
        public ActionResult returnbooks(string rdate,string bookcon,long? latefee , string issueby , string returnby, string  remark)
        {
            string query = $"insert into returnbooks values('{rdate}','{bookcon}',{latefee},'{issueby}','{returnby}','{remark}')";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {

                return Content("<script>alert('Return Books');location.href='/admin/returnbook'</script>");
            }
            else
            {
                return Content("<script>alert(' Not Return Books');location.href='/admin/returnbook'</script>");
            }
        }*/
        public ActionResult contact()
        {
            string query1 = "select * from tbl_contactUs order by sr desc";
            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            ViewBag.table2 = dt1;


            return View();
        }

        public ActionResult updatestatus(string email, long? status)
        {
            if (!email.IsEmpty() && status.HasValue)
            {
                int s = status == 0 ? 1 : 0;
                string query = $"update Register set status={s} where email='{email}'";
=======
                 file_thumbnail.SaveAs(Server.MapPath("/Content/Video_pic/" + file_thumbnail.FileName));
                return Content("<script>alert('Video  Added');location.href='/admin/VideoSubmission'</script>");
            }
            else
            {
                return Content("<script>alert('Video Not Added');location.href='/admin/VideoSubmission'</script>");
            }
        }
        public ActionResult Contact()
        {
            string query2 = "select * from tbl_contactUs order by sr desc";
            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ViewBag.table2 = dt2;
            return View();
        }
      /*  public ActionResult AddContact(string name, string email, string )
        {

        }*/

        public ActionResult AssignmentSub()
        {
            string query = "select * from tbl_saveAssignment order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            string query2 = "select * from tbl_batch order by sr desc";
            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            ViewBag.table = dt;
            ViewBag.table2 = dt2;
            return View();
        }
        [HttpPost]
        public ActionResult assignment(string ddl_batch, string txt_subject, string txt_title, HttpPostedFileBase file_assignment, string txt_desc, string txt_teacher,DateTime date_lastdate)
        {
            string query = $"insert into tbl_saveAssignment values('{ddl_batch}','{txt_subject}','{txt_title}','{file_assignment.FileName}','{txt_desc}','{txt_teacher}','{date_lastdate.ToString("yyyy-MM-dd")}','{DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")}',1)";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
                file_assignment.SaveAs(Server.MapPath("/Content/assignment_pic/" + file_assignment.FileName));
                return Content("<script>alert('Assignment Added');location.href='/admin/AssignmentSub'</script>");
            }
            else
            {
                return Content("<script>alert('Assignment Not Added');location.href='/admin/AssignmentSub'</script>");
            }
        }
        public ActionResult Upload()
        {
            return View();
        }
        public ActionResult ManageStudent()
        {
        string query =    "select* from tbl_student left join tbl_batch on tbl_student.batch = tbl_batch.sr order by regdate";
            SqlDataAdapter sda = new SqlDataAdapter(query,con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.data = dt;
            return View();
        }
        public ActionResult updatestatus(string email, int? status)
        {
            if(!email.IsEmpty() && status.HasValue)
            {
                int s = status == 0 ? 1 : 0;
                string query = $"update tbl_student set status={s} where emailid='{email}'";
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                int r = cmd.ExecuteNonQuery();
                con.Close();
                return Content("<script>alert('Status updated');location.href='/admin/ManageStudent'</script>");
            }
            else
            {
                return Content("<script>alert('Try again');location.href='/admin/ManageStudent'</script>");
            }
        }
<<<<<<< HEAD
       public ActionResult returnb()
        {
            string query = $"select * from  returnbook order by return_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.data = dt;
            return View();
        }
       public ActionResult plenty()
        {
            string query = $"select * from  register order by user_id desc";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.data = dt;
           
            return View();
        }
        public ActionResult plentyset(long? user_id,decimal fine , string paid)
        {
            string query = $"insert into plenty values({user_id},{fine},'{paid}')";
=======
        public ActionResult logout()
        {
            Session.Remove("admin");
            return Content("<script>alert('Logged out');location.href='/home/index      '</script>");
        }
        public ActionResult managaassignment()
        {
            string query = $"select * from tbl_submittedtask left join tbl_saveAssignment on taskno=tbl_saveAssignment.sr left join tbl_student on tbl_submittedtask.userid=tbl_student.emailid order by tbl_submittedtask.sr desc";
            SqlDataAdapter sda = new SqlDataAdapter (query,con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.assignment = dt;
            return View();
        }
        public ActionResult notes()
        {
            string query = "select * from tbl_batch order by sr desc";
            SqlDataAdapter sda = new SqlDataAdapter (query,con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ViewBag.table1 = dt;
            return View();
        }
        public ActionResult savenotes(string txt_title, string txt_desc, string txt_teacher,int ddl_batch, HttpPostedFileBase file_notes)
        {
            string query = $"insert into tbl_notes values('{txt_title}','{txt_desc}','{txt_teacher}','{file_notes.FileName}',{ddl_batch},'{DateTime.Now.ToString("yyyy-MM-dd")}')";
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            if (result > 0)
            {
<<<<<<< HEAD

                return Content("<script>alert('Penalty Added Successfull');location.href='/admin/plenty'</script>");
            }
            else
            {
                return Content("<script>alert(' Not Return Books');location.href='/admin/plenty'</script>");
            }
            
        }
    }
}
=======
                file_notes.SaveAs(Server.MapPath("/Content/notes/" + file_notes.FileName));
                return Content("<script>alert('notes added successfully');location.href='/admin/notes'</script>");
            }
            else
            {
                return Content("<script>alert('notes not added');location.href='/admin/notes'</script>");
            }
        
        }
    }
}
>>>>>>> 2425ef3c89d2db9b48a4c62a1f1ad08f282f0c37
