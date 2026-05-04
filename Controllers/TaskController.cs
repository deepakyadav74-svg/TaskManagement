using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using TaskManagement.Models;

namespace TaskManagement.Controllers
{
    public class TaskController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public JsonResult CreateTask(TaskModel taskmdl)
        {

            try
            {
                string query = "insert into Tasks(Title, Description, isCompleted) values(@Title,@Description,@isCompleted)";
                using (SqlConnection con = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Title", taskmdl.Title);
                        cmd.Parameters.AddWithValue("@Description", taskmdl.Description);
                        cmd.Parameters.AddWithValue("@isCompleted", false);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Task Created Successfully!!" });
            }
            catch(Exception ex)
            {
                return Json(new
                {
                    success=false,
                    message="There's error in addding task",
                    error=ex.Message
                });
            }
           
        }

        public JsonResult GetTasks()
        {
            try
            {
                List<TaskModel> tlist = new List<TaskModel>();
                using (SqlConnection con = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand("select * from Tasks", con))
                    {
                        con.Open();
                        SqlDataReader rdr = cmd.ExecuteReader();
                        while (rdr.Read())
                        {
                            tlist.Add(new TaskModel
                            {
                                Id = Convert.ToInt32(rdr["Id"]),
                                Title = rdr["Title"].ToString(),
                                Description = rdr["Description"].ToString(),
                                isCompleted = Convert.ToBoolean(rdr["isCompleted"])
                            });
                        }
                    }
                }

                return Json(tlist, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "something went wrong in Getting Tasks",
                    error = ex.Message
                });
            }
            
        }

        [HttpPost]
        public JsonResult TaskDelete(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("delete from Tasks where Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();

                }

                return Json(new { success = true, message = "Task Deleted Successfully" });
            }
        }

        [HttpPost]
        public JsonResult TaskEdit(int id, string title, string description)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand("update Tasks set Title=@Title, Description=@Description where Id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Description", description);

                        con.Open();
                        int count = cmd.ExecuteNonQuery();
                        con.Close();

                        if (count > 0)
                        {
                            return Json(new { success = true, message = "Task updated" });
                        }
                        else
                        {
                            return Json(new { success = false, message = "Error!" });

                        }
                    }
                }
            }

            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
           
        }
    }
}