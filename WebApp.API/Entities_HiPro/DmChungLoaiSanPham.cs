using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmChungLoaiSanPham
{
    public Guid Oid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public string? TenChungLoaiTiengAnh { get; set; }

    public string? Dvt { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? TenChungLoaiSam { get; set; }

    public virtual ICollection<DmSanPhamPo> DmSanPhamPos { get; set; } = new List<DmSanPhamPo>();

    public virtual ICollection<DmSanPham> DmSanPhams { get; set; } = new List<DmSanPham>();

    public virtual ICollection<NvQuiTrinhCongNghe> NvQuiTrinhCongNghes { get; set; } = new List<NvQuiTrinhCongNghe>();
}
