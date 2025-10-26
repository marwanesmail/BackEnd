
namespace MyHealthcareApi.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = null!;
        public virtual AppUser AppUser { get; set; } = null!;
        public string? CompanyName { get; set; }
    }
}
