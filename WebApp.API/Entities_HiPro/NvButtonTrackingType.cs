using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvButtonTrackingType
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public int? NumberOfState { get; set; }

    public virtual ICollection<MapButtonAction> MapButtonActions { get; set; } = new List<MapButtonAction>();

    public virtual ICollection<NvButton> NvButtons { get; set; } = new List<NvButton>();

    public virtual ICollection<Tracking> Trackings { get; set; } = new List<Tracking>();
}
