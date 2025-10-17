using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo6.Models
{
    [Table("NthLoai_San_Pham")]
    [Index(nameof(MaLoai), IsUnique = true)]
    public class NthLoai_San_Pham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "Mã loại không được để trống")]
        [Display(Name = "Mã loại")]
        [StringLength(10, ErrorMessage = "Mã loại tối đa 10 ký tự")]
        public string MaLoai { get; set; }

        [Required(ErrorMessage = "Tên loại không được để trống")]
        [Display(Name = "Tên loại")]
        [StringLength(50, ErrorMessage = "Tên loại tối đa 50 ký tự")]
        public string TenLoai { get; set; }

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; }

        public ICollection<NthSan_Pham> NthSan_Phams { get; set; } = new List<NthSan_Pham>();
    }
}
