using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDanhSachKho
{
    public long Kid { get; set; }

    public string? MaKho { get; set; }

    public string? TenKho { get; set; }

    public long? ThuKhoId { get; set; }

    public string? TenThuKho { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? LoaiKho { get; set; }

    public bool? ChuyenKho { get; set; }

    public virtual ICollection<FgPhieuNhapKho> FgPhieuNhapKhos { get; set; } = new List<FgPhieuNhapKho>();

    public virtual ICollection<FgwhPhanQuyenKho> FgwhPhanQuyenKhos { get; set; } = new List<FgwhPhanQuyenKho>();

    public virtual ICollection<LibDanhMucKhoKhuVuc> LibDanhMucKhoKhuVucs { get; set; } = new List<LibDanhMucKhoKhuVuc>();

    public virtual ICollection<LibViTriKho> LibViTriKhos { get; set; } = new List<LibViTriKho>();
}
