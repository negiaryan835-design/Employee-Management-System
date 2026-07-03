using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WebApplication1.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public LoginController(
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Login user)
        {
            var existingUser =
                _context.Logins.FirstOrDefault(x =>
                    x.Username == user.Username &&
                    x.Password == user.Password);

            if (existingUser != null)
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name,
                        existingUser.Username)
                };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]));

                var creds = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds);

                string jwtToken =
                    new JwtSecurityTokenHandler()
                    .WriteToken(token);

                Response.Cookies.Append(
                    "JwtToken",
                    jwtToken);
                HttpContext.Session.SetString(
    "Username",
    existingUser.Username);

                return RedirectToAction(
                    "Dashboard",
                    "Employee");
            }

            ViewBag.Message =
                "Invalid Username or Password";

            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Login user)
        {
            var existingUser =
                _context.Logins.FirstOrDefault(x =>
                    x.Username == user.Username);

            if (existingUser != null)
            {
                ViewBag.Message =
                    "Username Already Exists";

                return View();
            }

            _context.Logins.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("JwtToken");

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}