using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChGomNhomChuyenBaoCao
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

    public string? TenNhom2 { get; set; }

    public virtual ICollection<ChNhomChuyenBaoCao> ChNhomChuyenBaoCaos { get; set; } = new List<ChNhomChuyenBaoCao>();

    public virtual ChGomNhomChuyenBaoCao? ChaNavigation { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual ICollection<ChGomNhomChuyenBaoCao> InverseChaNavigation { get; set; } = new List<ChGomNhomChuyenBaoCao>();

    public virtual Employee? UpdatedByNavigation { get; set; }
}
