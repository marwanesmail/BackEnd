using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHealthcareApi.Data;
using MyHealthcareApi.Models;

namespace MyHealthcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 🧾 عرض كل الصيدليات التي تنتظر موافقة الأدمن
        [HttpGet("pending-pharmacies")]
        public async Task<IActionResult> GetPendingPharmacies()
        {
            var pending = await _context.Pharmacies
                .Where(p => !p.IsApproved)
                .ToListAsync();

            return Ok(pending);
        }

        // ✅ اعتماد صيدلية
        [HttpPost("approve-pharmacy/{id}")]
        public async Task<IActionResult> ApprovePharmacy(int id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return NotFound();

            pharmacy.IsApproved = true;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "تمت الموافقة على الصيدلية بنجاح ✅" });
        }

        // ❌ رفض صيدلية
        [HttpPost("reject-pharmacy/{id}")]
        public async Task<IActionResult> RejectPharmacy(int id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return NotFound();

            _context.Pharmacies.Remove(pharmacy);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "تم حذف الصيدلية ❌" });
        }

        // 🧑‍⚕️ عرض الأطباء الذين يحتاجون مراجعة
        [HttpGet("pending-doctors")]
        public async Task<IActionResult> GetPendingDoctors()
        {
            var doctors = await _context.Doctors
                .Where(d => string.IsNullOrEmpty(d.LicenseImageUrl))
                .ToListAsync();

            return Ok(doctors);
        }

        // 📋 عرض جميع المستخدمين
        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userManager.Users
                .Select(u => new { u.Id, u.UserName, u.Email })
                .ToListAsync();

            return Ok(users);
        }
    }
}
