using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChNhomChuyenBaoCao
{
    public Guid Oid { get; set; }

    public string? TenNhom { get; set; }

    public Guid? Cha { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public int? Stt { get; set; }

    public virtual ChGomNhomChuyenBaoCao? ChaNavigation { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual ICollection<DmChuyen> DmChuyens { get; set; } = new List<DmChuyen>();

    public virtual Employee? UpdatedByNavigation { get; set; }
}
