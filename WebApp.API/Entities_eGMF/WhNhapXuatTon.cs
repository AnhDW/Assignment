using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhNhapXuatTon
{
    public long Nxtid { get; set; }

    public string? SoPhieuNsx { get; set; }

    public DateOnly? NgayNhapKho { get; set; }

    public long? Kid { get; set; }

    public long? Ctnkid { get; set; }

    public long? Ctxkid { get; set; }

    public long? Ctpshid { get; set; }

    public string? NguoiKhoaPhieu { get; set; }

    public DateTime? NgayKhoaPhieu { get; set; }

    public int TonDau { get; set; }

    public int NhapTrongKy { get; set; }

    public int SoanTrongKy { get; set; }

    public int XuatTrongKy { get; set; }

    public int? TonCuoiKy { get; set; }

    public DateOnly? NgayThangNsx { get; set; }

    public int? Nam { get; set; }

    public int? Thang { get; set; }

    public string? SoRo { get; set; }

    public long? RoId { get; set; }

    public long CayId { get; set; }

    public long? Ctpgdid { get; set; }

    public string? MaCay { get; set; }

    public float? Sl { get; set; }

    public long? Vtid { get; set; }
}
