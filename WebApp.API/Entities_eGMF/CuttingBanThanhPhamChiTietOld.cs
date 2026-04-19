using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBanThanhPhamChiTietOld
{
    public long Ctbtpid { get; set; }

    public string? BarcodeBtp { get; set; }

    public long? Dhbtpid { get; set; }

    public string? Size { get; set; }

    public int? SoBan { get; set; }

    public int? SoLuong { get; set; }

    public int? BatDau { get; set; }

    public int? KetThuc { get; set; }

    public long? Poid { get; set; }

    public string? Pono { get; set; }

    public string? Mau { get; set; }

    public string? ListPoid { get; set; }

    public long? ChiTietId { get; set; }

    public string? Dan { get; set; }

    public string? Gach { get; set; }

    public int? Sttmau { get; set; }

    public int? Sttpo { get; set; }

    public int? SoLuongMauKhongTt { get; set; }

    public virtual ICollection<CuttingDanhSachBarcodeBtpOld> CuttingDanhSachBarcodeBtpOlds { get; set; } = new List<CuttingDanhSachBarcodeBtpOld>();

    public virtual CuttingDatHangBanThanhPhamOld? Dhbtp { get; set; }
}
