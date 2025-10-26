using System;
using System.ComponentModel.DataAnnotations;

namespace MyHealthcareApi.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        public string SenderId { get; set; } = string.Empty;
        public virtual AppUser Sender { get; set; } = null!; // ← لازم تكون virtual

        [Required]
        public string ReceiverId { get; set; } = string.Empty;
        public virtual AppUser Receiver { get; set; } = null!; // ← ولازم تكون virtual

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}
