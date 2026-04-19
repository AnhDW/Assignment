using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDmctDungChung
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? Item { get; set; }

    public string? TenTile { get; set; }

    public int? NhomTiLe { get; set; }

    public virtual ICollection<OmmDonHangDmctDungChungMauSanPham> OmmDonHangDmctDungChungMauSanPhams { get; set; } = new List<OmmDonHangDmctDungChungMauSanPham>();

    public virtual ICollection<OmmDonHangDmctDungChungTiLeSize> OmmDonHangDmctDungChungTiLeSizes { get; set; } = new List<OmmDonHangDmctDungChungTiLeSize>();
}
