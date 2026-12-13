
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpRegistrationForm.Models;
using EmpRegistrationForm.Data;

namespace EmpRegistrationForm.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor Dependency Injection
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // GET: Employee/Index
        public async Task<IActionResult> Index(string searchString)
        {
            var employeeList = _context.Employees.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                employeeList = employeeList.Where(e =>
                    e.FirstName.Contains(searchString) ||
                    e.LastName.Contains(searchString) ||
                    e.Email.Contains(searchString) ||
                    (e.Department != null && e.Department.Contains(searchString)) ||
                    (e.Phone != null && e.Phone.Contains(searchString))
                );
            }

            ViewBag.SearchString = searchString;

            ViewBag.TotalEmployees = await _context.Employees.CountAsync();

            ViewBag.TotalDepartments = await _context.Employees
                .Select(e => e.Department)
                .Distinct()
                .CountAsync();

            ViewBag.TotalSalary = await _context.Employees
                .SumAsync(e => (decimal?)e.Salary) ?? 0;

            return View(await employeeList.ToListAsync());
        }

        // GET: Employee/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employee/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                var existingEmployee = await _context.Employees
                    .FindAsync(employee.Id);

                if (existingEmployee == null)
                {
                    return NotFound();
                }

                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.Email = employee.Email;
                existingEmployee.Department = employee.Department;
                existingEmployee.Phone = employee.Phone;
                existingEmployee.DateOfJoining = employee.DateOfJoining;
                existingEmployee.Salary = employee.Salary;

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(employee);
        }

        // GET: Employee/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
    