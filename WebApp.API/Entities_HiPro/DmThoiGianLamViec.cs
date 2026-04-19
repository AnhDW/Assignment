using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmThoiGianLamViec
{
    public Guid Oid { get; set; }

    public string? NgayTrongTuan { get; set; }

    public DateTime? ThoiGianBatDau { get; set; }

    public double? SoGioLamViec { get; set; }

    public int? SoPhut { get; set; }

    public int? SoGiay { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public virtual ICollection<NvQuiTrinhCongNgheDonGium> NvQuiTrinhCongNgheDonGia { get; set; } = new List<NvQuiTrinhCongNgheDonGium>();

    public virtual ICollection<NvQuiTrinhCongNghe> NvQuiTrinhCongNghes { get; set; } = new List<NvQuiTrinhCongNghe>();
}
