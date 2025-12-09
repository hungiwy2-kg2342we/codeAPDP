using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SE07203_F1.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ClassSectionId { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending / Confirmed / Rejected

        [Required]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        public int? ConfirmationByAccountId { get; set; }

        public DateTime? ConfirmationDate { get; set; }

        public string? Notes { get; set; }

        // --- Navigation Properties ---
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [ForeignKey("ClassSectionId")]
        public ClassSection ClassSection { get; set; }

        [ForeignKey("ConfirmationByAccountId")]
        public Account? ConfirmationBy { get; set; }
    }
}
