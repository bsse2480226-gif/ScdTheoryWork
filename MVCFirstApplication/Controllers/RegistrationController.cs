using Microsoft.AspNetCore.Mvc;
using MVCFirstApplication.Models;
using MVCFirstApplication.Models.Entity;

namespace MVCFirstApplication.Controllers
{
    public class RegistrationController : Controller
    {
        private AppDbContext _context;

        public RegistrationController(AppDbContext context) {
            _context = context;
        }
        public IActionResult Index()
        {  
            return View();
        }
        [HttpPost]
        public IActionResult Index(User user) {
            if (ModelState.IsValid) {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }
    }
}
