using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MyHealthcareApi.Data;
using MyHealthcareApi.Hubs;
using MyHealthcareApi.Models;

namespace MyHealthcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PharmacyController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationsHub> _hubContext;
        private readonly IWebHostEnvironment _env;

        public PharmacyController(AppDbContext context, IHubContext<NotificationsHub> hubContext, IWebHostEnvironment env)
        {
            _context = context;
            _hubContext = hubContext;
            _env = env;
        }

        // ✅ إضافة صيدلية جديدة (تسجيل صيدلية)
        [HttpPost("register")]
        public async Task<IActionResult> RegisterPharmacy([FromForm] PharmacyRegisterDto dto)
        {
            if (dto == null)
                return BadRequest("البيانات غير مكتملة.");

            // 🧾 رفع صور المستندات
            string licensePath = await SaveFile(dto.LicenseImage);
            string taxPath = await SaveFile(dto.TaxDocument);

            // 🏥 إنشاء كيان الصيدلية في قاعدة البيانات
            var pharmacy = new Pharmacy
            {
                PharmacyName = dto.PharmacyName,
                Address = dto.Address,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                LicenseImagePath = licensePath,
                TaxDocumentPath = taxPath,
                IsApproved = false // في انتظار موافقة الأدمن
            };

            _context.Pharmacies.Add(pharmacy);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم تسجيل الصيدلية بنجاح، بانتظار موافقة الإدارة." });
        }

        // ✅ دالة مساعدة لحفظ الملفات في السيرفر
        private async Task<string> SaveFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return string.Empty;

            var folderPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{fileName}";
        }

        // ✅ الصيدلية ترد على طلب المريض بخصوص دواء
        [HttpPost("respond")]
        public async Task<IActionResult> RespondToRequest([FromBody] PharmacyResponseDto dto)
        {
            if (dto == null)
                return BadRequest("البيانات غير مكتملة.");

            var pharmacy = await _context.Pharmacies.FindAsync(dto.PharmacyId);
            if (pharmacy == null)
                return NotFound("الصيدلية غير موجودة.");

            // 💾 حفظ الرد في قاعدة البيانات
            var response = new PharmacyResponse
            {
                PharmacyId = dto.PharmacyId,
                PatientId = dto.PatientId,
                MedicineName = dto.MedicineName,
                IsAvailable = dto.IsAvailable,
                Note = dto.Note,
                RespondedAt = DateTime.UtcNow
            };

            _context.PharmacyResponses.Add(response);
            await _context.SaveChangesAsync();

            // 🔔 إرسال إشعار فوري للمريض عبر SignalR
            await _hubContext.Clients.Group(NotificationsHub.GetUserGroup(dto.PatientId))
                .SendAsync("ReceiveNotification", new
                {
                    Title = "رد من الصيدلية",
                    Message = pharmacy.PharmacyName + " ردت على طلبك بشأن " + dto.MedicineName,
                    response.IsAvailable,
                    response.Note
                });

            return Ok(new { message = "تم إرسال الرد للمريض بنجاح." });
        }

        // ✅ عرض كل الردود المخزنة (للإدارة)
        [HttpGet("responses")]
        public async Task<IActionResult> GetAllResponses()
        {
            var responses = await _context.PharmacyResponses
                .Include(r => r.Pharmacy)
                .ToListAsync();

            return Ok(responses);
        }
    }

    // ====================== DTOs ======================

    /// <summary>
    /// بيانات تسجيل الصيدلية الجديدة.
    /// </summary>
    public class PharmacyRegisterDto
    {
        public string PharmacyName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public IFormFile? LicenseImage { get; set; }
        public IFormFile? TaxDocument { get; set; }
    }

    /// <summary>
    /// بيانات رد الصيدلية على طلب المريض.
    /// </summary>
    public class PharmacyResponseDto
    {
        public int PharmacyId { get; set; }
        public string PatientId { get; set; } = null!;
        public string MedicineName { get; set; } = null!;
        public bool IsAvailable { get; set; }
        public string? Note { get; set; }
    }
}
