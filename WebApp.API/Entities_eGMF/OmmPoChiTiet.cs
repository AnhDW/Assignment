using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoChiTiet
{
    public long Poctid { get; set; }

    public long? Poid { get; set; }

    public string? Dvt { get; set; }

    public int? TiLe { get; set; }

    public int? SoLuongKh { get; set; }

    public int? SoLuongSbd { get; set; }

    public int? SoLuongTpdaNhap { get; set; }

    public long? Clid { get; set; }

    public string? TenChungLoaiTiengViet { get; set; }

    public string? TenChungLoaiTiengAnh { get; set; }

    public string? MaChungLoai { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? SoLuongDaPhanBo { get; set; }

    public int? SoLuongConLai { get; set; }

    public DateTime? NgayChuanBiSx { get; set; }

    public double? HoanThanh { get; set; }

    public string? SoHopDong { get; set; }

    public long? PoctidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual ICollection<OmmKeHoachThang> OmmKeHoachThangs { get; set; } = new List<OmmKeHoachThang>();

    public virtual ICollection<OmmPoChiTietSizeBreakDown> OmmPoChiTietSizeBreakDowns { get; set; } = new List<OmmPoChiTietSizeBreakDown>();
}
