using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuSoanHang
{
    public long ChiTietPhieuSoanHangId { get; set; }

    public long? PhieuSoanHangId { get; set; }

    public long? Ddhpoid { get; set; }

    public long? Ctlcpid { get; set; }

    public long? Polcpid { get; set; }

    public long? Vtid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public string? Dvt { get; set; }

    public string? QuyCach { get; set; }

    public string? MatVatTuGhep { get; set; }

    public string? LoaiNpl { get; set; }

    public string? DienGiai { get; set; }

    public double? SoLuongYeuCau { get; set; }

    public double? SoLuongThucSoan { get; set; }

    public long? ChiTietLenhId { get; set; }

    public string? Lot { get; set; }

    public float? TieuHao1 { get; set; }

    public float? TieuHao2 { get; set; }

    public float? TieuHao3 { get; set; }

    public long? ChiTietDonDatHangId { get; set; }

    public virtual WhPhieuSoanHang? PhieuSoanHang { get; set; }

    public virtual ICollection<WhChiTietPhieuSoanHangChiTietCay> WhChiTietPhieuSoanHangChiTietCays { get; set; } = new List<WhChiTietPhieuSoanHangChiTietCay>();
}
