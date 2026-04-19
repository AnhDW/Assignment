using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class AXulyketoanNguyenphulieuThanhly
{
    public long Id { get; set; }

    public string? MaHang { get; set; }

    public string? MaVatTu { get; set; }

    public string? TenVatTu { get; set; }

    public string? Dvt { get; set; }

    public double? SoLuong { get; set; }

    public DateTime? ThoiGianXacNhan { get; set; }

    public string? MaChungTu { get; set; }

    public string? MaHangGoc { get; set; }

    public string? DanhSachPo { get; set; }

    public string? MaKeToan { get; set; }

    public long? Vtid { get; set; }

    public string? PhieuXuatGoc { get; set; }

    public string? MaCay { get; set; }
}
