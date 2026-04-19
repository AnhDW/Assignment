using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProKeHoachSanXuatChiTietMau
{
    public long Id { get; set; }

    public DateTime? NgaySanXuat { get; set; }

    public int? SoLuongYeuCau { get; set; }

    public int? TinhTrang { get; set; }

    public string? GhiChu { get; set; }

    public int? Sam { get; set; }

    public int? LotNo { get; set; }

    public string? MauSanPham { get; set; }

    public long? ProChuyenId { get; set; }

    public long? ProSanPhamId { get; set; }

    public Guid? OidMapping { get; set; }

    public bool? IsActived { get; set; }
}
