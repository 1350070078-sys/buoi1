using System.ComponentModel.DataAnnotations;

namespace FlightBookingCore.Models
{
    public class SanBay
    {
        [Key]
        [StringLength(3)]
        public string MaSanBay { get; set; } // Ví dụ: HAN, SGN

        [Required]
        public string TenSanBay { get; set; }

        public string ThanhPho { get; set; }

        public virtual ICollection<ChuyenBay> ChuyenBaysDi { get; set; }
        public virtual ICollection<ChuyenBay> ChuyenBaysDen { get; set; }
    }
}