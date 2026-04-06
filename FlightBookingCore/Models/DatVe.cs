using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingCore.Models
{
    public class DatVe
    {
        [Key]
        public int MaDatVe { get; set; }

        [Required]
        public int MaChuyenBay { get; set; }

        [Required]
        public int MaKH { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Range(1, 10, ErrorMessage = "Số lượng vé từ 1 đến 10")]
        public int SoLuongVe { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [ForeignKey("MaChuyenBay")]
        public virtual ChuyenBay ChuyenBay { get; set; }

        [ForeignKey("MaKH")]
        public virtual KhachHang KhachHang { get; set; }
    }
}