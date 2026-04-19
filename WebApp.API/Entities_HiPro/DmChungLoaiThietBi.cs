using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmChungLoaiThietBi
{
    public Guid Oid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? TenChungLoai { get; set; }

    public Guid? NhomChungLoai { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public byte[]? Photo { get; set; }

    public string? Urlhinh { get; set; }

    public string? KiHieu { get; set; }

    public Guid? QuyCach { get; set; }

    public string? TenChungLoaiSam { get; set; }

    public virtual ICollection<DmCongDoan> DmCongDoans { get; set; } = new List<DmCongDoan>();

    public virtual ICollection<DmSoKimTheoMay> DmSoKimTheoMays { get; set; } = new List<DmSoKimTheoMay>();

    public virtual ICollection<DmThietBiSam> DmThietBiSams { get; set; } = new List<DmThietBiSam>();

    public virtual ICollection<DmThietBi> DmThietBis { get; set; } = new List<DmThietBi>();

    public virtual DmNhomChungLoaiThietBi? NhomChungLoaiNavigation { get; set; }

    public virtual ICollection<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; } = new List<NvQuiTrinhCongNgheChiTiet>();

    public virtual ICollection<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; } = new List<NvQuiTrinhCongNgheDonGiaChiTiet>();

    public virtual ICollection<NvSoDoChuyenTramChungLoaiThietBi> NvSoDoChuyenTramChungLoaiThietBis { get; set; } = new List<NvSoDoChuyenTramChungLoaiThietBi>();

    public virtual QuyCachThietBi? QuyCachNavigation { get; set; }
}
