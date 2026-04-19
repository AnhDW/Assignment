using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProChuyen
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public int? Stt { get; set; }

    public string? TenLoaiChuyen { get; set; }

    public long? ProLoaiChuyenId { get; set; }

    public long? ProNhaMayId { get; set; }

    public Guid? OidMapping { get; set; }

    public int? Xuongid { get; set; }

    public virtual ICollection<ProCheckPoint> ProCheckPoints { get; set; } = new List<ProCheckPoint>();

    public virtual ICollection<ProKeHoachSanXuat> ProKeHoachSanXuats { get; set; } = new List<ProKeHoachSanXuat>();

    public virtual ProLoaiChuyen? ProLoaiChuyen { get; set; }

    public virtual ProNhaMay? ProNhaMay { get; set; }
}
