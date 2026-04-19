using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingHoachToanLuuKhaiBaoMaster
{
    public int Id { get; set; }

    public long? NhomCatId { get; set; }

    public string? MaHang { get; set; }

    public long? Dhid { get; set; }

    public string? TenChungLoai { get; set; }

    public string? ListPo { get; set; }

    public string? ListMau { get; set; }

    public string? SizeBatDau { get; set; }
}
