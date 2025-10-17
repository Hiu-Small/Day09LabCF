using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo6.Models
{
    [Table("NthSan_Pham")]
    [Index(nameof(MaSanPham), IsUnique = true)]
    public class NthSan_Pham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Display(Name = "Mã Sản Phẩm")]
        [Required(ErrorMessage = "Mã sản phẩm là bắt buộc")]
        [StringLength(10)]
        public string MaSanPham { get; set; }

        [Display(Name = "Tên Sản Phẩm")]
        public string TenSanPham { get; set; }

        [Display(Name = "Hình Ảnh")]
        public string HinhAnh { get; set; }

        [Display(Name = "Số Lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Đơn Giá")]
        public decimal DonGia { get; set; }

        [Display(Name = "Loại Sản Phẩm")]
        [Required(ErrorMessage = "Phải chọn loại sản phẩm")]
        public int MaLoai { get; set; }

        [ForeignKey(nameof(MaLoai))]
        public NthLoai_San_Pham? NthLoai_San_Pham { get; set; }
    }
}
