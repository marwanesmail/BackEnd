using System.ComponentModel.DataAnnotations;

namespace MyHealthcareApi.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        // علاقة الدكتور مع المستخدم الأساسي (AppUser)
        public string AppUserId { get; set; } = null!;
        public virtual AppUser AppUser { get; set; } = null!;

        public string? Specialty { get; set; }

        // صورة الكرنيه أو الترخيص
        public string? LicenseImageUrl { get; set; }

        // ✅ خاصية موافقة الأدمن
        public bool IsApproved { get; set; } = false;
    }
}
