using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class Tracking
{
    public long Id { get; set; }

    public long? NvButtonId { get; set; }

    public DateTime? State1Time { get; set; }

    public DateTime? State2Time { get; set; }

    public DateTime? State3Time { get; set; }

    public DateTime? State4Time { get; set; }

    public DateTime? State5Time { get; set; }

    public DateTime? State6Time { get; set; }

    public long? TrackingTypeId { get; set; }

    public virtual NvButtonTrackingType? TrackingType { get; set; }
}
