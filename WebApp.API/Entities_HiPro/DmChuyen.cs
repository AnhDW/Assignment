using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmChuyen
{
    public Guid Oid { get; set; }

    public int? MaChuyen { get; set; }

    public string? TenChuyen { get; set; }

    public Guid? XiNghiep { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Gcrecord { get; set; }

    public int? Stt { get; set; }

    public Guid? ChNhomChuyenBaoCao { get; set; }

    public int? IdChuyenOmm { get; set; }

    public virtual ICollection<ChKhaiBaoKeHoachUsdchuyen> ChKhaiBaoKeHoachUsdchuyens { get; set; } = new List<ChKhaiBaoKeHoachUsdchuyen>();

    public virtual ChNhomChuyenBaoCao? ChNhomChuyenBaoCaoNavigation { get; set; }

    public virtual ICollection<DmLaoDong> DmLaoDongs { get; set; } = new List<DmLaoDong>();

    public virtual ICollection<EmployeeTaiKhoanDmChuyenChuyen> EmployeeTaiKhoanDmChuyenChuyens { get; set; } = new List<EmployeeTaiKhoanDmChuyenChuyen>();

    public virtual ICollection<NvKeHoachSanXuat> NvKeHoachSanXuats { get; set; } = new List<NvKeHoachSanXuat>();

    public virtual ICollection<NvLaoDongNgayChiTiet> NvLaoDongNgayChiTiets { get; set; } = new List<NvLaoDongNgayChiTiet>();

    public virtual ICollection<NvNhapChiTietNangSuatMaster> NvNhapChiTietNangSuatMasters { get; set; } = new List<NvNhapChiTietNangSuatMaster>();

    public virtual ICollection<NvSoDoChuyen> NvSoDoChuyens { get; set; } = new List<NvSoDoChuyen>();

    public virtual DmXiNghiep? XiNghiepNavigation { get; set; }
}
