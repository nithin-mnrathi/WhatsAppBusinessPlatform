
using System.ComponentModel.DataAnnotations;

namespace WhatsAppBusinessPlatform.Models
{
    public class FormSubmission
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public bool Consent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
