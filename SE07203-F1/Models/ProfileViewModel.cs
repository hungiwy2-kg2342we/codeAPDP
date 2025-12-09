using System.ComponentModel.DataAnnotations;

namespace SE07203_F1.Models
{
    public class ProfileViewModel
    {
        public int AccountId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Giới tính")]
        [StringLength(1)]
        public string? Gender { get; set; }

        [Display(Name = "Số điện thoại")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Địa chỉ")]
        [StringLength(255)]
        public string? AddressLine1 { get; set; }

        [Display(Name = "Thành phố")]
        [StringLength(100)]
        public string? City { get; set; }

        [Display(Name = "Quốc gia")]
        [StringLength(100)]
        public string? Country { get; set; }
    }
}
