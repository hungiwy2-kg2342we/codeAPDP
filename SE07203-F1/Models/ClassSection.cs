using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SE07203_F1.Models
{
    public class ClassSection
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Code { get; set; } // Mã lớp (ví dụ: IT101_K65_T1)
        
        [StringLength(10)]
        public string Room { get; set; } // Phòng học

        // Khóa ngoại
        public int CourseId { get; set; }
        public int LecturerId { get; set; }

        // Navigation Properties
        public virtual Course Course { get; set; } // Giả định có model Course
        public virtual Lecturer Lecturer { get; set; } // Giả định có model Lecturer
        
        // Mối quan hệ 1-n (Một ClassSection có nhiều Enrollment)
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        
        // Mối quan hệ 1-n (Một ClassSection có nhiều ClassSession)
        public virtual ICollection<ClassSession> ClassSessions { get; set; } = new List<ClassSession>();


    }
}