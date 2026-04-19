using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingDanhSachBarcodeBtpBoSungOld
{
    public long Id { get; set; }

    public long? BarCodeId { get; set; }

    public string? BarCode { get; set; }

    public int? SoLuongBoSung { get; set; }

    public DateTime? NgayBoSung { get; set; }

    public string? NguoiBoSung { get; set; }

    public DateTime? NgayTao { get; set; }

    public bool? DaIn { get; set; }

    public long? BarcodeMoiId { get; set; }

    public string? BarcodeMoi { get; set; }

    public string? TinhTrangBtp { get; set; }

    public bool? IsPhoiBo { get; set; }

    public bool? IsDanhSo { get; set; }

    public bool? IsCatXong { get; set; }

    public DateTime? NgayPhoiBo { get; set; }

    public DateTime? NgayDanhSo { get; set; }
}
