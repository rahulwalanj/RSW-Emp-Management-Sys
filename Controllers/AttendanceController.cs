using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Drawing;
using System.IO;
using Microsoft.EntityFrameworkCore;
using rsw_Emp_Managment.Data;
using rsw_Emp_Managment.Models;
using Microsoft.AspNetCore.Authorization;

namespace rsw_Emp_Managment.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }



        //get qr genetation
        [Authorize(Roles = "Admin,HR")]
        public IActionResult GenerateQR()
        {
            return View();
        }

        //post qr genetation
        [HttpPost]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> GenerateQR(string type)
        {
            if (string.IsNullOrEmpty(type))
                return Content("Invalid Type");

            // Create random token
            var token = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10);

            var session = new QRAttendanceSession
            {
                Token = token,
                Type = type,
                ValidFrom = DateTime.Now,
                ValidTo = DateTime.Now.AddHours(1), // Valid for 1 hour
                IsActive = true,
                CreatedBy = User.Identity.Name
            };

            _context.QRAttendanceSessions.Add(session);
            await _context.SaveChangesAsync();

            // Generate QR URL
            var url = $"{Request.Scheme}://{Request.Host}/Attendance/Scan?token={token}";

            // Generate QR Image
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20);

                using (MemoryStream ms = new MemoryStream())
                {
                    qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ViewBag.QRCodeImage = Convert.ToBase64String(ms.ToArray());
                }
            }

            ViewBag.Type = type;
            ViewBag.Token = token;

            return View();
        }





        // ===============================
        // 1️⃣ SCAN PAGE (GET)
        // ===============================
        public async Task<IActionResult> Scan(string token)
        {
            if (string.IsNullOrEmpty(token))
                return Content("Invalid QR Token.");

            var session = await _context.QRAttendanceSessions
                .FirstOrDefaultAsync(s => s.Token == token && s.IsActive);

            if (session == null)
                return Content("QR Session not found or inactive.");

            if (DateTime.Now < session.ValidFrom || DateTime.Now > session.ValidTo)
                return Content("QR Session expired.");

            // Send employees to view
            ViewBag.Token = token;
            ViewBag.Type = session.Type;

            ViewBag.Employees = await _context.Employees
                .Where(e => e.IsActive)
                .ToListAsync();

            return View();
        }


        // ===============================
        // 2️⃣ MARK ATTENDANCE (POST)
        // ===============================
        [HttpPost]
        public async Task<IActionResult> MarkAttendance(string token, int? selectedEmployeeId, string manualEmployeeId)
        {
            if (string.IsNullOrEmpty(token))
                return Content("Invalid request.");

            var session = await _context.QRAttendanceSessions
                .FirstOrDefaultAsync(s => s.Token == token && s.IsActive);

            if (session == null)
                return Content("Invalid or expired QR.");

            if (DateTime.Now < session.ValidFrom || DateTime.Now > session.ValidTo)
                return Content("QR expired.");

            // Determine employee
            Employee employee = null;

            if (selectedEmployeeId.HasValue)
            {
                employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeId == selectedEmployeeId.Value);
            }
            else if (!string.IsNullOrEmpty(manualEmployeeId))
            {
                if (int.TryParse(manualEmployeeId, out int empId))
                {
                    employee = await _context.Employees
                        .FirstOrDefaultAsync(e => e.EmployeeId == empId);
                }
            }

            if (employee == null)
                return Content("Employee not found.");

            var today = DateTime.Today;

            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == employee.EmployeeId && a.Date == today);

            // ===============================
            //  IN LOGIC
            // ===============================
            if (session.Type == "IN")
            {
                if (attendance != null && attendance.InTime != null)
                    return Content("IN already marked.");

                if (attendance == null)
                {
                    attendance = new Attendance
                    {
                        EmployeeId = employee.EmployeeId,
                        Date = today,
                        InTime = DateTime.Now,
                        Status = "Present"
                    };

                    _context.Attendances.Add(attendance);
                }
                else
                {
                    attendance.InTime = DateTime.Now;
                }
            }

            // ===============================
            //  OUT LOGIC
            // ===============================
            if (session.Type == "OUT")
            {
                if (attendance == null || attendance.InTime == null)
                    return Content("Please mark IN first.");

                if (attendance.OutTime != null)
                    return Content("OUT already marked.");

                attendance.OutTime = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Attendance marked successfully!";

            return RedirectToAction("GenerateQR");
        }
    }
}
