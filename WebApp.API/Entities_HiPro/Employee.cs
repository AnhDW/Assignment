using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class Employee
{
    public Guid Oid { get; set; }

    public Guid? PhongBan { get; set; }

    public string? UserName { get; set; }

    public bool? IsActive { get; set; }

    public bool? ChangePasswordOnFirstLogon { get; set; }

    public string? StoredPassword { get; set; }

    public bool? MoKhoaThongSoDo { get; set; }

    public bool? LuuThongSoDo { get; set; }

    public bool? BanHanhThongSoDo { get; set; }

    public bool? MoKhoaHeSo { get; set; }

    public bool? KhoaHeSo { get; set; }

    public bool? CapNhatHeSo { get; set; }

    public bool? PhanQuyenCheckPoint { get; set; }

    public bool? CapNhatGia { get; set; }

    public bool? TaoPhieuYctb { get; set; }

    public bool? CdxacNhan { get; set; }

    public bool? BoSungSlmayRa { get; set; }

    public bool? BoSungSlnhapKho { get; set; }

    public bool? CapNhatGiaBaoCaoNangSuat { get; set; }

    public bool? CapNhatSoVaoChuyen { get; set; }

    public bool? CapNhatDinhMuc { get; set; }

    public virtual ICollection<ChBlank> ChBlankCreatedByNavigations { get; set; } = new List<ChBlank>();

    public virtual ICollection<ChBlank> ChBlankUpdatedByNavigations { get; set; } = new List<ChBlank>();

    public virtual ICollection<ChGomNhomChuyenBaoCao> ChGomNhomChuyenBaoCaoCreatedByNavigations { get; set; } = new List<ChGomNhomChuyenBaoCao>();

    public virtual ICollection<ChGomNhomChuyenBaoCao> ChGomNhomChuyenBaoCaoUpdatedByNavigations { get; set; } = new List<ChGomNhomChuyenBaoCao>();

    public virtual ICollection<ChHoSoCongTy> ChHoSoCongTyCreatedByNavigations { get; set; } = new List<ChHoSoCongTy>();

    public virtual ICollection<ChHoSoCongTy> ChHoSoCongTyUpdatedByNavigations { get; set; } = new List<ChHoSoCongTy>();

    public virtual ICollection<ChKhaiBaoKeHoachUsd> ChKhaiBaoKeHoachUsdCreatedByNavigations { get; set; } = new List<ChKhaiBaoKeHoachUsd>();

    public virtual ICollection<ChKhaiBaoKeHoachUsd> ChKhaiBaoKeHoachUsdUpdatedByNavigations { get; set; } = new List<ChKhaiBaoKeHoachUsd>();

    public virtual ICollection<ChKhaiBaoKeHoachUsdchuyen> ChKhaiBaoKeHoachUsdchuyenCreatedByNavigations { get; set; } = new List<ChKhaiBaoKeHoachUsdchuyen>();

    public virtual ICollection<ChKhaiBaoKeHoachUsdchuyen> ChKhaiBaoKeHoachUsdchuyenUpdatedByNavigations { get; set; } = new List<ChKhaiBaoKeHoachUsdchuyen>();

    public virtual ICollection<ChNhomChuyenBaoCao> ChNhomChuyenBaoCaoCreatedByNavigations { get; set; } = new List<ChNhomChuyenBaoCao>();

    public virtual ICollection<ChNhomChuyenBaoCao> ChNhomChuyenBaoCaoUpdatedByNavigations { get; set; } = new List<ChNhomChuyenBaoCao>();

    public virtual ICollection<ChTimeShowVideo> ChTimeShowVideoCreatedByNavigations { get; set; } = new List<ChTimeShowVideo>();

    public virtual ICollection<ChTimeShowVideo> ChTimeShowVideoUpdatedByNavigations { get; set; } = new List<ChTimeShowVideo>();

    public virtual ICollection<DmPhongBan> DmPhongBanCreatedByNavigations { get; set; } = new List<DmPhongBan>();

    public virtual ICollection<DmPhongBan> DmPhongBanUpdatedByNavigations { get; set; } = new List<DmPhongBan>();

    public virtual ICollection<EmployeeRoleEmployeeRolesEmployeeEmployee> EmployeeRoleEmployeeRolesEmployeeEmployees { get; set; } = new List<EmployeeRoleEmployeeRolesEmployeeEmployee>();

    public virtual ICollection<EmployeeTaiKhoanDmChuyenChuyen> EmployeeTaiKhoanDmChuyenChuyens { get; set; } = new List<EmployeeTaiKhoanDmChuyenChuyen>();

    public virtual ICollection<EmployeeTaiKhoanDmXiNghiepXiNghiep> EmployeeTaiKhoanDmXiNghiepXiNghieps { get; set; } = new List<EmployeeTaiKhoanDmXiNghiepXiNghiep>();

    public virtual Person OidNavigation { get; set; } = null!;

    public virtual DmPhongBan? PhongBanNavigation { get; set; }
}
