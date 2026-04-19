using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrPhongBanLuongCoDinh
{
    public long Id { get; set; }

    public int? IdPhongBan { get; set; }

    public DateOnly? ThangTinhLuong { get; set; }

    public double? ThuongHtkh { get; set; }

    public double? UsdthucTe { get; set; }

    public double? UsdhoTro { get; set; }

    public double? DonGia { get; set; }

    public double? DonGiaToiThieu { get; set; }

    public double? UsdthucHien { get; set; }

    public double? QuyLuongHopDong { get; set; }
}
