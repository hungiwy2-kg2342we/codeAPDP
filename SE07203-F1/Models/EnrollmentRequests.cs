using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SE07203_F1.Models
{
    public class EnrollmentRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ClassSectionId { get; set; }

        [Required]
        [StringLength(50)]
        public EnrollmentStatus Status { get; set; }

        [Required]
        public DateTime RequestDate { get; set; }

        // ID của người xác nhận (Giáo viên/Admin)
        public int? ConfirmationByAccountId { get; set; }

        public DateTime? ConfirmationDate { get; set; }

        public string Notes { get; set; }

        // --- Navigation Properties ---

        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; }

        [ForeignKey("ClassSectionId")]
        public virtual ClassSection ClassSection { get; set; }
    }
}