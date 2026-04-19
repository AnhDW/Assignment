using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangTietKiemPo
{
    public long ChiTietPoid { get; set; }

    public long? ChiTietId { get; set; }

    public long? Poid { get; set; }

    public string? Pono { get; set; }

    public double? SoLuongTieuHao { get; set; }

    public virtual OmmBangTietKiemChiTiet? ChiTiet { get; set; }
}
