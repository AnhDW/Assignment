using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvKeHoachSanXuat
{
    public Guid Oid { get; set; }

    public long? Khtid { get; set; }

    public DateTime? NgaySanXuat { get; set; }

    public int? SoLuongYeuCau { get; set; }

    public string? TinhTrang { get; set; }

    public string? GhiChu { get; set; }

    public int? Sam { get; set; }

    public string? LotNo { get; set; }

    public Guid? Chuyen { get; set; }

    public Guid? SanPham { get; set; }

    public int? OptimisticLockField { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public DateTime? NgayKetThuc { get; set; }

    public int? Stt { get; set; }

    public Guid? ChuyenOld { get; set; }

    public bool? IsCompleted { get; set; }

    public DateTime? CompleteTime { get; set; }

    public virtual DmChuyen? ChuyenNavigation { get; set; }

    public virtual DmSanPhamPo? SanPhamNavigation { get; set; }
}
