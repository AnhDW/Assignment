using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTram
{
    public Guid Oid { get; set; }

    public int? Stt { get; set; }

    public int? TongThoiGian { get; set; }

    public string? TenTram { get; set; }

    public Guid? SoDoChuyen { get; set; }

    public Guid? CumCongDoan { get; set; }

    public int? OptimisticLockField { get; set; }

    public bool? IsChon { get; set; }

    public int? SttsoDoChuyen { get; set; }

    public int? Ttgtt { get; set; }

    public int? Ns { get; set; }

    public virtual DmCumCongDoan? CumCongDoanNavigation { get; set; }

    public virtual ICollection<NvSoDoChuyenTramChungLoaiThietBi> NvSoDoChuyenTramChungLoaiThietBis { get; set; } = new List<NvSoDoChuyenTramChungLoaiThietBi>();

    public virtual ICollection<NvSoDoChuyenTramCongDoan> NvSoDoChuyenTramCongDoans { get; set; } = new List<NvSoDoChuyenTramCongDoan>();

    public virtual ICollection<NvSoDoChuyenTramLaoDong> NvSoDoChuyenTramLaoDongs { get; set; } = new List<NvSoDoChuyenTramLaoDong>();

    public virtual ICollection<NvSoDoChuyenTramSoMayThietBi> NvSoDoChuyenTramSoMayThietBis { get; set; } = new List<NvSoDoChuyenTramSoMayThietBi>();

    public virtual ICollection<NvSoDoChuyenTramThietBiHoTro> NvSoDoChuyenTramThietBiHoTros { get; set; } = new List<NvSoDoChuyenTramThietBiHoTro>();

    public virtual NvSoDoChuyen? SoDoChuyenNavigation { get; set; }
}
