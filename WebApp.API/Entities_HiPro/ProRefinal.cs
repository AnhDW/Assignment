using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProRefinal
{
    public long Id { get; set; }

    public long? ProKhsxId { get; set; }

    public long? CheckPointId { get; set; }

    public long? ProNsclId { get; set; }

    public DateTime? NgayGioKiem { get; set; }

    public int? SoLuongKiem { get; set; }

    public int? HangDatHienTai { get; set; }

    public double? DoAm { get; set; }

    public int? SoLoi { get; set; }

    public virtual ICollection<ProRefinalChiTietLoi> ProRefinalChiTietLois { get; set; } = new List<ProRefinalChiTietLoi>();
}
