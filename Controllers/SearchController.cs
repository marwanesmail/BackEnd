using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHealthcareApi.Data;
using MyHealthcareApi.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace MyHealthcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationsHub> _hub;

        public SearchController(AppDbContext context, IHubContext<NotificationsHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        [HttpPost("search-medicine")]
        public async Task<IActionResult> SearchMedicine([FromBody] MedicineSearchRequest request)
        {
            // ✅ الصيدليات القريبة حسب المسافة المحددة (كمثال)
            var nearbyPharmacies = await _context.Pharmacies
                .Where(p => p.IsApproved &&
                            CalculateDistance(p.Latitude, p.Longitude, request.Latitude, request.Longitude) <= request.SearchRadiusKm)
                .ToListAsync();

            // 🔔 إرسال إشعار لكل صيدلية قريبة
            foreach (var pharmacy in nearbyPharmacies)
            {
                await _hub.Clients.Group($"pharmacy-{pharmacy.Id}")
                    .SendAsync("ReceiveNotification", $"مريض يبحث عن دواء: {request.MedicineName}");
            }

            return Ok(new { Count = nearbyPharmacies.Count, Message = "تم إرسال الطلب للصيدليات القريبة." });
        }

        // 🧮 حساب المسافة بين نقطتين (كيلومتر)
        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double R = 6371; // نصف قطر الأرض
            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }

    // 📦 موديل الطلب من المريض
    public class MedicineSearchRequest
    {
        public string MedicineName { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double SearchRadiusKm { get; set; } = 5;
    }
}
