using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.API.Entities
{
    [Table("SoDoChuyen")]
    public class LineDiagram
    {
        public int Id { get; set; }
        public string ChuyenId { get; set; }
        public int? MaChuyen { get; set; }
        public string TenChuyen { get; set; }
        public string SoDoChuyenId { get; set; }
        public string SoPhieu {  get; set; }
        public string? MaSanPham {  get; set; }
        [Column("NgayCapNhat")]
        public DateTime UpdateDate { get; set; } = DateTime.Now;
        [Column("NgayTao")]
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = false;
        public string? LastUser { get; set; }
    }
}
