using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgDoKim
{
    public long Dkid { get; set; }

    public long? Bcid { get; set; }

    public DateTime? ScanTime { get; set; }

    public string? MaMau { get; set; }

    public long? Poid { get; set; }

    public int? SoLuongThung { get; set; }

    public int? SoLuongThucTe { get; set; }

    public string? KetQua { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? LoaiDoKim { get; set; }

    public int? LanDo { get; set; }

    public long? Mcid { get; set; }

    public string? TenMay { get; set; }

    public string? LichSuCapNhat { get; set; }

    public virtual OmmPackingListChiTietBarCode? Bc { get; set; }

    public virtual LibMayDoKim? Mc { get; set; }
}
