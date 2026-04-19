using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ButtonTracking
{
    public long Id { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? CurrentAliasState { get; set; }

    public long? TrackingId { get; set; }

    public virtual ICollection<NvButton> NvButtons { get; set; } = new List<NvButton>();
}
