using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using rsw_Emp_Managment.Data;
using rsw_Emp_Managment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;


namespace rsw_Emp_Managment.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployeesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Employees   
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Employees.Include(e => e.Department);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Employees/Details/id
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Create
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Create()
        {
            var users = await _userManager.Users
                   .Select(u => new { u.Id, u.Email })
                   .ToListAsync();

            ViewBag.Users = new SelectList(users, "Id", "Email");

            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.IsActive),
                                                  "DepartmentId",
                                                  "DepartmentName");
            return View();
        }

        //Post: Employees/Create
        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,FullName,Email,DateOfBirth,Salary,DepartmentId,IsActive,Address,ApplicationUserId")] Employee employee)
        {
            // VALIDATION: Prevent linking the same user to multiple employees
            if (!string.IsNullOrEmpty(employee.ApplicationUserId))
            {
                var already = _context.Employees.Any(e => e.ApplicationUserId == employee.ApplicationUserId);
                if (already)
                {
                    ModelState.AddModelError("ApplicationUserId", "Selected user is already linked to another employee.");
                }
            }
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //Reload
            var users = await _userManager.Users.Select(u => new { u.Id, u.Email }).ToListAsync();
            ViewBag.Users = new SelectList(users, "Id", "Email", employee.ApplicationUserId);

            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.IsActive),
                                                  "DepartmentId",
                                                  "DepartmentName",
                                                  employee.DepartmentId);

            return View(employee);
        }



        // GET: Employees/Edit/id
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            var users = await _userManager.Users
                  .Select(u => new { u.Id, u.Email })
                  .ToListAsync();

            ViewBag.Users = new SelectList(users, "Id", "Email", employee.ApplicationUserId);
            ViewData["DepartmentId"] = new SelectList(_context.Departments.Where(d => d.IsActive), "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // POST: Employees/Edit/id
        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmployeeId,FullName,Email,DateOfBirth,Salary,DepartmentId,IsActive,Address,ApplicationUserId")] Employee employee)
        {

            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            //  VALIDATION: Prevent user being assigned to multiple employees
            if (!string.IsNullOrEmpty(employee.ApplicationUserId))
            {
                var already = _context.Employees
                    .Any(e => e.ApplicationUserId == employee.ApplicationUserId
                           && e.EmployeeId != employee.EmployeeId);

                if (already)
                {
                    ModelState.AddModelError("ApplicationUserId", "Selected user is already linked to another employee.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmployeeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            var users = await _userManager.Users.Select(u => new { u.Id, u.Email }).ToListAsync();
            ViewBag.Users = new SelectList(users, "Id", "Email", employee.ApplicationUserId);

            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // GET: Employees/Delete/id
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employees/Delete/id
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                //Delete
                _context.Employees.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.EmployeeId == id);
        }
    }
}
