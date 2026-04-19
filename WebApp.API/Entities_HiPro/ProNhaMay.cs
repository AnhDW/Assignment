using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProNhaMay
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public int? Stt { get; set; }

    public long? ProCongTyId { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProChuyen> ProChuyens { get; set; } = new List<ProChuyen>();

    public virtual ProCongTy? ProCongTy { get; set; }
}
