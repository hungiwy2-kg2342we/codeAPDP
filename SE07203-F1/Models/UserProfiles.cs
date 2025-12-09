using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SE07203_F1.Models
{
    public class UserProfile
    {
        [Key]
        public int ProfileID { get; set; }

        [ForeignKey("Account")]
        public int AccountId { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AddressLine1 { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }

        // Navigation property 1-1
        public Account Account { get; set; }
    }
}