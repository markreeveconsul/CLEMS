using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using System.IO;

namespace ENTRYSYSTEM2.Pages
{
    public class IndexModel : PageModel
    {
        private readonly string connectionString;

        public IndexModel()
        {
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "record.db");
            connectionString = $"Data Source={dbPath}";
        }

        [BindProperty] public string StudentId { get; set; }
        [BindProperty] public string Action { get; set; }

        public List<Record> Records { get; set; } = new();
        public string Message { get; set; }
        public int TotalRecords { get; set; }

        // ✅ MAIN PAGE LOAD (SECURITY CHECK)
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("LoggedIn") != "true")
                return RedirectToPage("/Login/Index");

            LoadRecords();
            return Page();
        }

        // 🔐 NAME API
        public JsonResult OnGetNameById(string studentId)
        {
            return new JsonResult(new { name = GetStudentName(studentId) });
        }

        //  POST ENTRY
        public IActionResult OnPost()
        {
            if (HttpContext.Session.GetString("LoggedIn") != "true")
                return RedirectToPage("/Login/Index");

            if (string.IsNullOrWhiteSpace(StudentId) || string.IsNullOrWhiteSpace(Action))
            {
                Message = "Incomplete Input";
                TempData["MsgType"] = "error";
                LoadRecords();
                return Page();
            }

            string studentName = GetStudentName(StudentId);

            if (string.IsNullOrWhiteSpace(studentName))
            {
                Message = "Student not found";
                TempData["MsgType"] = "error";
                LoadRecords();
                return Page();
            }

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO logs (name, student_id, action, timestamp)
                    VALUES ($name, $student_id, $action, $timestamp)";

                cmd.Parameters.AddWithValue("$name", studentName);
                cmd.Parameters.AddWithValue("$student_id", StudentId);
                cmd.Parameters.AddWithValue("$action", Action);
                cmd.Parameters.AddWithValue("$timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                cmd.ExecuteNonQuery();
            }

            Message = Action == "IN"
                ? $"✔ {studentName} timed in"
                : $"✖ {studentName} timed out";

            TempData["MsgType"] = Action == "IN" ? "success" : "error";

            LoadRecords();
            return Page();
        }

        //  GET STUDENT NAME
        private string GetStudentName(string studentId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT name 
                    FROM students 
                    WHERE student_id = $id
                    LIMIT 1";

                cmd.Parameters.AddWithValue("$id", studentId);

                return cmd.ExecuteScalar()?.ToString();
            }
        }

        // LOAD TODAY RECORDS
        private void LoadRecords()
        {
            Records.Clear();

            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT * FROM logs
                    WHERE DATE(timestamp) = DATE('now','localtime')
                    ORDER BY timestamp DESC";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Records.Add(new Record
                        {
                            Name = reader["name"].ToString(),
                            StudentId = reader["student_id"].ToString(),
                            Action = reader["action"].ToString(),
                            Timestamp = DateTime.Parse(reader["timestamp"].ToString())
                        });
                    }
                }
            }

            TotalRecords = Records.Count;
        }

        //  LOGOUT HANDLER
        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login/Index");
        }
    }

    public class Record
    {
        public string Name { get; set; }
        public string StudentId { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
    }
}