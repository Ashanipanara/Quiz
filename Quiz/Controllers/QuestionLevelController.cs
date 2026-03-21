using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Quiz.Models;

namespace Quiz.Controllers
{
    [CheckAccess]
    public class QuestionLevelController : Controller
    {

        private IConfiguration configuration;

        public QuestionLevelController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public IActionResult QuestionLevelList()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_MST_QuestionLevel_SelectAll";
            command.Parameters.AddWithValue("@UserID", CommonVariable.UserID() ?? 0);
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }

        public IActionResult QuestionLevelDelete(int QuestionLevelID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_MST_QuestionLevel_Delete";
                    command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = QuestionLevelID;
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariable.UserID() ?? 0;



                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "QuestionLevel deleted successfully.";
                return RedirectToAction("QuestionLevelList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the QuestionLevel: " + ex.Message;
                return RedirectToAction("QuestionLevelList");
            }
        }
        public IActionResult QuestionLevelAdd(int? QuestionLevelID)
        {
            UserDropDown();
            if (QuestionLevelID == null)
            {
                //var m = new CountryModel
                //{
                //    CreationDate = DateTime.Now
                //};
                return View();
            }

            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "[PR_MST_QuestionLevel_SelectbyID]";
            command.Parameters.AddWithValue("@QuestionLevelID", QuestionLevelID);
           command.Parameters.AddWithValue("@UserID", CommonVariable.UserID() ?? 0);
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            Mquestionlevel model = new Mquestionlevel();

            foreach (DataRow dataRow in table.Rows)
            {
                model.QuestionLevelID = Convert.ToInt32(dataRow["QuestionLevelID"]);
                model.QuestionLevel = dataRow["QuestionLevel"].ToString();
                model.UserID = Convert.ToInt32(dataRow["UserID"]);

            }
            return View(model);
           
        }

        public IActionResult QuestionLevelDetails(int QuestionLevelID)
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "[PR_MST_QuestionLevel_SelectbyID]";
                command.Parameters.AddWithValue("@QuestionLevelID", QuestionLevelID);
                command.Parameters.AddWithValue("@UserID", CommonVariable.UserID() ?? 0);
                SqlDataReader reader = command.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(reader);
                return View(table);
            }
        }
        [HttpPost]
        public IActionResult QuestionLevelAddEdit(Mquestionlevel model)
        {
            ModelState.Remove("UserID");
            if (ModelState.IsValid)
            {
                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                if (model.QuestionLevelID == null)
                {
                    command.CommandText = "PR_MST_QuestionLevel_Insert";
                }
                else
                {
                    command.CommandText = "PR_MST_QuestionLevel_Update";
                    command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = model.QuestionLevelID;
                }

                
                command.Parameters.Add("@QuestionLevel", SqlDbType.VarChar).Value = model.QuestionLevel;

                //command.Parameters.Add("@UserID", SqlDbType.VarChar).Value = model.UserID;
                // command.Parameters.AddWithValue("@UserID", CommonVariable.UserID());
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = CommonVariable.UserID() ?? 0;
                command.ExecuteNonQuery();
                return RedirectToAction("QuestionLevelList");
            }

            UserDropDown();
            return View("QuestionLevelAdd", model);
        }
        public void UserDropDown()
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = System.Data.CommandType.StoredProcedure;
            command2.CommandText = "PR_MST_User_Dropdown";
            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<UserDropDownModel> userList = new List<UserDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                UserDropDownModel model = new UserDropDownModel();
                model.UserID = Convert.ToInt32(data["UserID"]);
                model.UserName = data["UserName"].ToString();
                userList.Add(model);
            }
            ViewBag.UserList = userList;
        }
    }
}
