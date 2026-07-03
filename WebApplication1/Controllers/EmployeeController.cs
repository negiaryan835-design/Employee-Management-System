using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            ViewBag.Departments =
                _context.Departments.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Save(Employee emp)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Departments =
                    _context.Departments.ToList();

                return View("Index");
            }

            _context.Employees.Add(emp);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Display()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            var employees =
                _context.Employees.ToList();

            ViewBag.TotalEmployees =
                employees.Count;

            return View(employees);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            var emp = _context.Employees
                .FirstOrDefault(x =>
                    x.EmployeeId == id);

            ViewBag.Departments =
                _context.Departments.ToList();

            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            _context.Employees.Update(emp);

            _context.SaveChanges();

            return RedirectToAction("Display");
        }

        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            var emp = _context.Employees
                .FirstOrDefault(e =>
                    e.EmployeeId == id);

            if (emp != null)
            {
                _context.Employees.Remove(emp);

                _context.SaveChanges();
            }

            return RedirectToAction("Display");
        }

        public IActionResult Search(string searchText)
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            var employees = _context.Employees
                .Where(x =>
                    x.EmployeeName.Contains(searchText))
                .ToList();

            ViewBag.TotalEmployees =
                employees.Count;

            return View("Display", employees);
        }

        public IActionResult SortSalary()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction(
                    "Login",
                    "Login");
            }

            var employees = _context.Employees
                .OrderByDescending(x =>
                    x.Salary)
                .ToList();

            ViewBag.TotalEmployees =
                employees.Count;

            return View("Display", employees);
        }
        public JsonResult SearchEmployee(string term)
        {
            var employees = _context.Employees
                .Where(e => e.EmployeeName.Contains(term))
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeName
                })
                .ToList();

            return Json(employees);
        }
        public JsonResult GetEmployee(int id)
        {
            var employee = _context.Employees
                .FirstOrDefault(e => e.EmployeeId == id);

            return Json(employee);
        }
        public IActionResult Reports()
        {
            var departmentData = _context.Employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToList();

            ViewBag.DepartmentData = departmentData;

            return View();
        }
        public IActionResult Dashboard()
        {
            ViewBag.TotalEmployees =
                _context.Employees.Count();

            ViewBag.TotalDepartments =
                _context.Employees
                        .Select(e => e.Department)
                        .Distinct()
                        .Count();

            ViewBag.Today =
                DateTime.Now.ToString("dd MMM yyyy");
            ViewBag.RecentEmployees =
    _context.Employees
            .OrderByDescending(e => e.EmployeeId)
            .Take(5)
            .ToList();

            return View();
        }
    }
}