using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ChatApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ChatAppContext _context;
        
        public AccountController(ChatAppContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login() => View();

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please enter all required information!";
                return View();
            }

            // Hash password and find user
            string hash = GetMd5Hash(password);
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == hash);

            if (user != null)
            {
                // Save info to session
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("DisplayName", user.DisplayName ?? user.Username);
                return RedirectToAction("Index", "Chat");
            }

            ViewBag.Error = "Invalid username or password!";
            return View();
        }

        // GET: /Account/Register
        public IActionResult Register() => View();

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(string username, string phoneNumber, string displayName, string password, string confirmPassword)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(phoneNumber) || 
                string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please fill in all required fields!";
                return View();
            }

            // Validate password match
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match!";
                return View();
            }

            // Validate password length
            if (password.Length < 6)
            {
                ViewBag.Error = "Password must be at least 6 characters!";
                return View();
            }

            // Validate phone number format (simple validation)
            if (!System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^[0-9]{10,15}$"))
            {
                ViewBag.Error = "Phone number must be 10-15 digits!";
                return View();
            }

            // Check if username already exists
            if (_context.Users.Any(u => u.Username == username))
            {
                ViewBag.Error = "Username already exists!";
                return View();
            }

            // Check if phone number already exists
            if (_context.Users.Any(u => u.PhoneNumber == phoneNumber))
            {
                ViewBag.Error = "Phone number is already in use!";
                return View();
            }

            try
            {
                // Create new user
                var user = new User
                {
                    Username = username,
                    PhoneNumber = phoneNumber,
                    DisplayName = displayName,
                    PasswordHash = GetMd5Hash(password),
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                // Auto login after register
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("DisplayName", user.DisplayName);

                return RedirectToAction("Index", "Chat");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred: " + ex.Message;
                return View();
            }
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Hash password with MD5 (Note: MD5 is not secure, should use BCrypt or Identity)
        private string GetMd5Hash(string input)
        {
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
