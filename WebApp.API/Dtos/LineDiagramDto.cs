using System.ComponentModel.DataAnnotations.Schema;
using WebApp.API.Dtos_HiPro;

namespace WebApp.API.Dtos
{
    public class LineDiagramDto
    {
        public int Id { get; set; }
        public string ChuyenId { get; set; }
        public int MaChuyen { get; set; }
        public string TenChuyen { get; set; }
        public string SoDoChuyenId { get; set; }
        public string SoPhieu { get; set; }
        public string? MaSanPham { get; set; }
        public DateTime UpdateDate { get; set; } = DateTime.Now;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = false;
        public string? LastUser { get; set; }

        public DmChuyenDto? Chuyen { get; set; }
        public NvSoDoChuyenDto? SoDoChuyen { get; set; }
    }
}
