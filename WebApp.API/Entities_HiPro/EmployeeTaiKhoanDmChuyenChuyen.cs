using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class EmployeeTaiKhoanDmChuyenChuyen
{
    public Guid? Chuyens { get; set; }

    public Guid? TaiKhoan { get; set; }

    public Guid Oid { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual DmChuyen? ChuyensNavigation { get; set; }

    public virtual Employee? TaiKhoanNavigation { get; set; }
}
