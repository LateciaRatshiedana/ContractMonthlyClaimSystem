using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Index()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string username, string password)
        {
            var user = _context.UserAccounts
                               .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                // Store user info in session
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role); // e.g., Coordinator, Lecturer

                // Redirect based on role
                if (user.Role == "Coordinator")
                    return RedirectToAction("Index", "Approval");
                else
                    return RedirectToAction("Index", "Claim");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}


