using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHealthcareApi.Models
{
    public class PharmacyResponse
    {
        [Key]
        public int Id { get; set; }

        // 🔗 ربط الصيدلية بالرد
        [Required]
        public int PharmacyId { get; set; }
        public virtual Pharmacy Pharmacy { get; set; } = null!;

        // 🧍‍♂️ ربط المريض اللي طلب الدواء
        [Required]
        public string PatientId { get; set; } = null!;

        // 💊 اسم الدواء المطلوب
        [Required]
        [MaxLength(200)]
        public string MedicineName { get; set; } = null!;

        // ✅ هل الدواء متاح؟
        public bool IsAvailable { get; set; }

        // 📝 ملاحظات اختيارية من الصيدلية
        public string? Note { get; set; }

        // ⏰ وقت الرد
        public DateTime RespondedAt { get; set; } = DateTime.UtcNow;
    }
}
