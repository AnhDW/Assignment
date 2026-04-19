using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProSanPham
{
    public long Id { get; set; }

    public string? MaSanPham { get; set; }

    public string? MaDonHang { get; set; }

    public string? Po { get; set; }

    public int? SoLuongSanXuat { get; set; }

    public string? ThongSoValue1 { get; set; }

    public string? ThongSoCaption1 { get; set; }

    public bool? ThongSoCheck1 { get; set; }

    public string? ThongSoValue2 { get; set; }

    public string? ThongSoCaption2 { get; set; }

    public bool? ThongSoCheck2 { get; set; }

    public string? ThongSoValue3 { get; set; }

    public string? ThongSoCaption3 { get; set; }

    public bool? ThongSoCheck3 { get; set; }

    public string? ThongSoValue4 { get; set; }

    public string? ThongSoCaption4 { get; set; }

    public bool? ThongSoCheck4 { get; set; }

    public string? ThongSoValue5 { get; set; }

    public string? ThongSoCaption5 { get; set; }

    public bool? ThongSoCheck5 { get; set; }

    public string? ThongSoValue6 { get; set; }

    public string? ThongSoCaption6 { get; set; }

    public bool? ThongSoCheck6 { get; set; }

    public string? ThongSoValue7 { get; set; }

    public string? ThongSoCaption7 { get; set; }

    public bool? ThongSoCheck7 { get; set; }

    public string? ThongSoValue8 { get; set; }

    public string? ThongSoCaption8 { get; set; }

    public bool? ThongSoCheck8 { get; set; }

    public string? ThongSoValue9 { get; set; }

    public string? ThongSoCaption9 { get; set; }

    public bool? ThongSoCheck9 { get; set; }

    public string? ThongSoValue10 { get; set; }

    public string? ThongSoCaption10 { get; set; }

    public bool? ThongSoCheck10 { get; set; }

    public string? Color { get; set; }

    public long? ProKhachHangId { get; set; }

    public long? ProChungLoaiSanPhamId { get; set; }

    public long? ProTenMuaId { get; set; }

    public string? HinhMatTruocUrl { get; set; }

    public string? HinhMatSauUrl { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ProChungLoaiSanPham? ProChungLoaiSanPham { get; set; }

    public virtual ICollection<ProKeHoachSanXuat> ProKeHoachSanXuats { get; set; } = new List<ProKeHoachSanXuat>();

    public virtual ProKhachHang? ProKhachHang { get; set; }

    public virtual ProTenMua? ProTenMua { get; set; }
}
