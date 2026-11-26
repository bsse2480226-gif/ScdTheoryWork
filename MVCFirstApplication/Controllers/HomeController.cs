using Microsoft.AspNetCore.Mvc;
using MVCFirstApplication.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using MVCFirstApplication.Models.Entity;


namespace MVCFirstApplication.Controllers
{
    public class HomeController : Controller
    {
        private AppDbContext _context;
        public HomeController(AppDbContext context) {
            _context = context;
        }
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }
        public IActionResult Edit(int Id) {
            var user = _context.Users.FirstOrDefault(u => u.id == Id);
            if (user == null) {
                return NotFound();
            }
            return View(user);
        }
        [HttpPost]
        public IActionResult Edit(User user) {
            if ((string.IsNullOrEmpty(user.name) || string.IsNullOrEmpty(user.EmailAddress) || string.IsNullOrEmpty(user.Gender.ToString())))
            {
                return BadRequest("Name,email and Gender are required fields.");
            }
            else
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.id == user.id);

                existingUser.name = user.name;
                existingUser.EmailAddress = user.EmailAddress;
                existingUser.Gender = user.Gender;
                _context.Users.Update(existingUser);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            //if (ModelState.IsValid) {
            //    _context.Users.Update(user);
            //    _context.SaveChanges();
            //    return RedirectToAction("Index", "Home");
            //}
            return View(user);
        }
        public IActionResult Delete(int Id) {
            var user = _context.Users.FirstOrDefault(u=>u.id==Id);
            if (user == null) {
                return NotFound();

            }
            _context.Users.Remove(user);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
