using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class EmployeeTaiKhoanDmXiNghiepXiNghiep
{
    public Guid? XiNghieps { get; set; }

    public Guid? TaiKhoan { get; set; }

    public Guid Oid { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual Employee? TaiKhoanNavigation { get; set; }

    public virtual DmXiNghiep? XiNghiepsNavigation { get; set; }
}
