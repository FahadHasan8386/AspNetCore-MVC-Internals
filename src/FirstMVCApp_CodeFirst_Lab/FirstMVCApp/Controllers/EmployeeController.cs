using FirstMVCApp.EF;
using FirstMVCApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FirstMVCApp.Controllers
{

    public class EmployeeController : Controller
    {
        private readonly CompanyContext _context;

        public EmployeeController(CompanyContext context)
        {
            _context = context;
        }

        // Show All Employees
        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .ToList();

            return View(employees);
        }

        // Show Create Form
        public IActionResult Create()
        {
            ViewBag.DepartmentList = new SelectList(
                _context.Departments,
                "DepartmentId",
                "DepartmentName"
            );

            return View();
        }

        // Save Employee
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            ModelState.Remove("Department");

            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.DepartmentList = new SelectList(
                _context.Departments,
                "DepartmentId",
                "DepartmentName"
            );

            return View(employee);
        }
    }
}

