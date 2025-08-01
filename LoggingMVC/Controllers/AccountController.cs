using LoggingMVC.Data;
using LoggingMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace LoggingMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly LoggingDbContext _loggingDbContext;
        public AccountController(LoggingDbContext loggingDbContext)
        {
            _loggingDbContext = loggingDbContext;
        }
        public IActionResult Register ()=>View();
        public IActionResult Login ()=>View();
        [HttpPost]
        public async Task<IActionResult> Register(AppUser appUser)
        {
            try
            {
                appUser.PasswordHash = HashPassword(appUser.PasswordHash);
                _loggingDbContext.Users.Add(appUser);
                await _loggingDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            { 
               return View("Error");
            }
            return RedirectToAction("Login");
        }
        
        [HttpPost]
        public async Task<IActionResult> Login(string UserName,string PasswordHash)
        {
            try
            {
                string hased = HashPassword(PasswordHash);
                var User = _loggingDbContext.Users.FirstOrDefault(u => u.UserName == UserName && u.PasswordHash == hased);
                if (User != null)
                {
                    HttpContext.Session.SetInt32("UserID", User.Id);
                    HttpContext.Session.SetString("UserName", User.UserName);
                    HttpContext.Session.SetString("Role", User.Role);
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Error = "Invalid Login";
            }
            catch (Exception ex) 
            { 
                return View("Error");
            }
            return View();
        }
        public IActionResult Logout()
        {
            try
            {
                HttpContext.Session.Clear();
            }
            catch (Exception ex) 
            {
                return View("Error");
            }
            return RedirectToAction("Login");
        }
        private string HashPassword(string password)
        {
            try
            {
                using var sa = SHA256.Create();
                var bytes = sa.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }catch(Exception ex)
            {
                 throw ex;
            }
        }
    }
}
