
namespace MyHealthcareApi.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = null!;
        public virtual AppUser AppUser { get; set; } = null!;
        public string? Specialty { get; set; }
        // خصائص إضافية للطبيب
    }
}
