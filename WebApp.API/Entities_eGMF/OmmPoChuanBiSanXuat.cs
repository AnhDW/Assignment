using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoChuanBiSanXuat
{
    public long Pobid { get; set; }

    public string? TenBuoc { get; set; }

    public long? Bcbid { get; set; }

    public long? Poid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? Buoc { get; set; }

    public double? HoanThanh { get; set; }

    public double? PhanTramHt { get; set; }

    public long? ChuyenId { get; set; }

    public long? Khtid { get; set; }
}
