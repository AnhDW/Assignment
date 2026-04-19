using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvHeSoSoDoChuyenChiTiet
{
    public long Id { get; set; }

    public long? HeSoId { get; set; }

    public Guid? Tram { get; set; }

    public int? Stt { get; set; }

    public Guid? TramCongDoanOid { get; set; }

    public double? HeSo { get; set; }

    public Guid? LaoDongOid { get; set; }

    public string? TenThietBi { get; set; }

    public double? PhanTramHeSo { get; set; }

    public double? Bac { get; set; }

    public double? ThoiGianCheTao { get; set; }

    public double? TongThoiGianCheTao { get; set; }

    public string? HoTen { get; set; }

    public string? SoThe { get; set; }

    public string? TenCongDoan { get; set; }

    public virtual NvHeSoSoDoChuyen? HeSoNavigation { get; set; }

    public virtual NvSoDoChuyenTramCongDoan? TramCongDoanO { get; set; }
}
