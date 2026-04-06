using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingCore.Models
{
    public class ChuyenBay
    {
        [Key]
        public int MaChuyenBay { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn điểm đi")]
        [Display(Name = "Điểm đi")]
        public string MaSanBayDi { get; set; }

        [ForeignKey("MaSanBayDi")]
        public virtual SanBay? SanBayDi { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn điểm đến")]
        [Display(Name = "Điểm đến")]
        public string MaSanBayDen { get; set; }

        [ForeignKey("MaSanBayDen")]
        public virtual SanBay? SanBayDen { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày giờ khởi hành")]
        public DateTime NgayGioKhoiHanh { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá vé")]
        public decimal GiaVe { get; set; }

        [Required]
        [Display(Name = "Số ghế trống")]
        public int SoGheTrong { get; set; }
    }
}