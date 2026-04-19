using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmPhongBan
{
    public Guid Oid { get; set; }

    public string? Ma { get; set; }

    public string? Ten { get; set; }

    public Guid? ThuocNhom { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<DmPhongBan> InverseThuocNhomNavigation { get; set; } = new List<DmPhongBan>();

    public virtual DmPhongBan? ThuocNhomNavigation { get; set; }

    public virtual Employee? UpdatedByNavigation { get; set; }
}
