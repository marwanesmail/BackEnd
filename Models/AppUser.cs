using Microsoft.AspNetCore.Identity;

namespace MyHealthcareApi.Models
{
    // Application user extends IdentityUser so Identity manages username, password hash, email...
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        // يمكنك إضافة خصائص مشتركة لكل أنواع المستخدمين هنا
    }
}
