using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmCumCongDoan
{
    public Guid Oid { get; set; }

    public string? MaCum { get; set; }

    public string? TenCum { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public bool? TinhNangSuat { get; set; }

    public string? TenCumSam { get; set; }

    public virtual ICollection<DmCongDoan> DmCongDoans { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();

    public virtual ICollection<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; } = new List<NvQuiTrinhCongNgheDonGiaChiTiet>();

    public virtual ICollection<NvSoDoChuyenTram> NvSoDoChuyenTrams { get; set; } = new List<NvSoDoChuyenTram>();
}
