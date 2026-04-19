using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibChungLoaiTp
{
    public long Clid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoaiTiengAnh { get; set; }

    public string? TenChungLoaiTiengViet { get; set; }

    public string? Dvt { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? Mvt { get; set; }

    public string? TenMvt { get; set; }

    public string? MaNguyenLieu { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual ICollection<LibChungLoaiTpChiTiet> LibChungLoaiTpChiTiets { get; set; } = new List<LibChungLoaiTpChiTiet>();
}
