using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Enrollment
        // Khắc phục lỗi 404 bằng cách chuyển hướng đến action mặc định
        public IActionResult Index()
        {
            // CHÚ Ý: ĐÃ SỬA LỖI: Tên Action đúng là nameof(PendingEnrollments)

            // Chuyển hướng người dùng có vai trò Admin/Teacher đến trang xác nhận
            if (User.IsInRole("Admin") || User.IsInRole("Teacher"))
            {
                return RedirectToAction(nameof(PendingEnrollments));
            }

            // Chuyển hướng các vai trò khác (Student hoặc người dùng chưa đăng nhập) đến trang đăng ký
            return RedirectToAction(nameof(Register));
        }

        // --- Các Actions Đăng ký (Dành cho TẤT CẢ người dùng/Student) ---

        // GET: /Enrollment/Register
        public IActionResult Register()
        {
            // Trả về view "Register"
            return View();
        }

        // POST: /Enrollment/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int studentId, int classSectionId, string notes)
        {
            if (!_context.ClassSections.Any(c => c.Id == classSectionId))
            {
                ViewData["Error"] = "Khóa học không tồn tại!";
                return View();
            }

            if (_context.Enrollments.Any(e => e.StudentId == studentId && e.ClassSectionId == classSectionId))
            {
                ViewData["Error"] = "Bạn đã đăng ký lớp này rồi!";
                return View();
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                ClassSectionId = classSectionId,
                Status = "Pending",
                RequestDate = DateTime.Now,
                Notes = notes
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đăng ký khóa học thành công!";
            return RedirectToAction(nameof(Register));
        }

        // --- Các Actions Xác nhận (Chỉ dành cho Admin và Teacher) ---

        // GET: /Enrollment/PendingEnrollments
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> PendingEnrollments()
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.Status == "Pending")
                .Include(e => e.Student)
                .Include(e => e.ClassSection)
                .ToListAsync();

            return View(enrollments);
        }

        // GET: /Enrollment/Confirm/{id}
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Confirm(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.ClassSection)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (enrollment == null)
            {
                return NotFound();
            }

            return View("ConfirmEnrollment", enrollment);
        }

        // POST: /Enrollment/Confirm
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Confirm(int id, int accountId, string notes)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return NotFound();

            enrollment.Status = "Confirmed";
            enrollment.ConfirmationByAccountId = accountId;
            enrollment.ConfirmationDate = DateTime.Now;

            if (!string.IsNullOrEmpty(notes))
                enrollment.Notes += $"\n[Admin - {User.Identity.Name ?? accountId.ToString()}] " + notes;

            _context.Enrollments.Update(enrollment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xác nhận khóa học thành công!";
            return RedirectToAction(nameof(PendingEnrollments));
        }
    }
}