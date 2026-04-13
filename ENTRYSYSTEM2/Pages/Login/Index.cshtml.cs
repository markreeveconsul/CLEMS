using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace ENTRYSYSTEM2.Pages.Login
{
    public class LoginModel : PageModel   // <-- renamed from IndexModel
    {
        private readonly string AdminFile = "AdminData/Admins.json";

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public IActionResult OnPost()
        {
            if (!System.IO.File.Exists(AdminFile))
            {
                Message = "Admins.json not found!";
                return Page();
            }

            var admins = JsonSerializer.Deserialize<List<Admin>>(
                System.IO.File.ReadAllText(AdminFile)
            ) ?? new List<Admin>();

            var validAdmin = admins.FirstOrDefault(a =>
                a.Username == Username &&
                a.Password == Password &&
                a.Role == "Admin"
            );

            if (validAdmin != null)
            {
                HttpContext.Session.SetString("LoggedIn", "true");
                HttpContext.Session.SetString("Role", "Admin");

                return RedirectToPage("/Index");  // go to main page
            }

            Message = "Invalid username or password!";
            return Page();
        }
    }

    public class Admin
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
}