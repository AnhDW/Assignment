using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ThongSoThucThi
{
    public long Id { get; set; }

    public string? SpIndex { get; set; }

    public long? ThongSoDospsizeId { get; set; }

    public long? DungSaiId { get; set; }

    public long? ProKeHoachSanXuatId { get; set; }

    public string? Po { get; set; }

    public string? MauSanPham { get; set; }

    public bool? IsQa { get; set; }

    public long? CheckPointId { get; set; }

    public virtual ProKeHoachSanXuat? ProKeHoachSanXuat { get; set; }
}
