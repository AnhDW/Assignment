using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class PhieuKiemChatLuongTraiVaiCatDetail
{
    public long Id { get; set; }

    public long? IdMaster { get; set; }

    public string? Mau { get; set; }

    public string? Item { get; set; }

    public string? HinhVaiMau { get; set; }

    public string? LoangMau { get; set; }

    public string? DoBangPhan { get; set; }

    public string? ChiTietKiem { get; set; }

    public int? SoChiTiet { get; set; }

    public int? SoLuongKiem { get; set; }

    public int? SoLuongKhongDat { get; set; }

    public string? DauBam { get; set; }

    public string? LaDau { get; set; }

    public string? LaGiua { get; set; }

    public string? LaCuoi { get; set; }

    public string? Loi { get; set; }

    public string? GhiChu { get; set; }
}
