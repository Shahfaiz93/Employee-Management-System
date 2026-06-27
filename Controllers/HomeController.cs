using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmployeeDBcontext _context;

        public HomeController(EmployeeDBcontext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("User") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var employees = _context.Employees.ToList();

            ViewBag.TotalEmployees = employees.Count;

            ViewBag.AverageAge = employees.Count > 0
                ?(int)employees.Average(e => e.Emp_Age)
                : 0;

            ViewBag.TotalDepartments = employees
                .Select(e => e.Emp_Designation)
                .Distinct()
                .Count();
            ViewBag.TotalSalery = employees.Sum(e => e.Emp_Salery);


            ViewBag.RecentEmployees = employees
                .OrderByDescending(e => e.EMP_Id)
                .Take(5)
                .ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ??
                           HttpContext.TraceIdentifier
            });
        }
    }
}   