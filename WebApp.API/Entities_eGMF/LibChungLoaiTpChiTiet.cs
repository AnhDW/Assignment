using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibChungLoaiTpChiTiet
{
    public long Clctid { get; set; }

    public long? Clid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoaiTiengAnh { get; set; }

    public string? TenChungLoaiTiengViet { get; set; }

    public long? ChildClid { get; set; }

    public string? Dvt { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? TiLe { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual LibChungLoaiTp? Cl { get; set; }
}
