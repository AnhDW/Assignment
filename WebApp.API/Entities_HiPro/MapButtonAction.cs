using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class MapButtonAction
{
    public long Id { get; set; }

    public int? SourceAliasState { get; set; }

    public string? TargetState { get; set; }

    public long? TrackingTypeId { get; set; }

    public virtual NvButtonTrackingType? TrackingType { get; set; }
}
