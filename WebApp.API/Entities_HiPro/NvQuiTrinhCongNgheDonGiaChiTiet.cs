using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvQuiTrinhCongNgheDonGiaChiTiet
{
    public Guid Oid { get; set; }

    public int? Stt { get; set; }

    public int? ThoiGian { get; set; }

    public Guid? CumCongDoanC { get; set; }

    public DateTime? NgayTao { get; set; }

    public double? DonGia { get; set; }

    public int? GhiChuCongDoan { get; set; }

    public string? GhiChu { get; set; }

    public Guid? QuiTrinh { get; set; }

    public Guid? CongDoan { get; set; }

    public Guid? CongDoanChuan { get; set; }

    public Guid? ChungLoaiThietBi { get; set; }

    public int? OptimisticLockField { get; set; }

    public Guid? ThoiGianDm { get; set; }

    public Guid? ViTri { get; set; }

    public Guid? QuyCach { get; set; }

    public Guid? DinhMuc { get; set; }

    public Guid? ChiTiet { get; set; }

    public virtual DmChiTiet? ChiTietNavigation { get; set; }

    public virtual DmChungLoaiThietBi? ChungLoaiThietBiNavigation { get; set; }

    public virtual DmCongDoanChuan? CongDoanChuanNavigation { get; set; }

    public virtual DmCongDoan? CongDoanNavigation { get; set; }

    public virtual DmCumCongDoan? CumCongDoanCNavigation { get; set; }

    public virtual DmDinhMuc? DinhMucNavigation { get; set; }

    public virtual NvQuiTrinhCongNgheDonGium? QuiTrinhNavigation { get; set; }

    public virtual DmQuyCach? QuyCachNavigation { get; set; }

    public virtual DmThoiGian? ThoiGianDmNavigation { get; set; }

    public virtual DmViTri? ViTriNavigation { get; set; }
}
