using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPackingListChiTietBarCode
{
    public long Bcid { get; set; }

    public string? Barcode { get; set; }

    public int? Stt { get; set; }

    public int? SoLuong { get; set; }

    public string? Uccno { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Gpklid { get; set; }

    public DateTime? NgayMapUcc { get; set; }

    public long? NguoiMapUcc { get; set; }

    public string? TenNguoiMapUcc { get; set; }

    public long? TkidMapUcc { get; set; }

    public string? ThongTinChiTiet { get; set; }

    public long? Nkid { get; set; }

    public long? Xkid { get; set; }

    public int? TongSoLuong { get; set; }

    public int? TongCtns { get; set; }

    public string? MaRo { get; set; }

    public long? ChuyenMoiId { get; set; }

    public string? TenSize { get; set; }

    public double? SoKg { get; set; }

    public string? PalletXuat { get; set; }

    public bool? DaDanThung { get; set; }

    public DateTime? NgayDanThung { get; set; }

    public bool? IsCanMau { get; set; }

    public long? KhtidMoi { get; set; }

    public string? GhiChu { get; set; }

    public double? SoKgThung { get; set; }

    public string? MaThung { get; set; }

    public string? NguoiCapNhatKgMau { get; set; }

    public DateTime? NgayCapNhatKgMau { get; set; }

    public double? SoKgCu { get; set; }

    public virtual ICollection<FgDoKim> FgDoKims { get; set; } = new List<FgDoKim>();

    public virtual OmmPackingListGroup? Gpkl { get; set; }
}
