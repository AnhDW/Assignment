using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvButton
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? DiscoveredOnTopic { get; set; }

    public string? CmndTopic { get; set; }

    public string? PlOff { get; set; }

    public string? PlOn { get; set; }

    public string? UniqId { get; set; }

    public string? DevIds { get; set; }

    public string? TeleTopic { get; set; }

    public string? StatTopic { get; set; }

    public string? AvtyTopic { get; set; }

    public string? PlAvail { get; set; }

    public string? PlNotAvail { get; set; }

    public string? State { get; set; }

    public string? Lwt { get; set; }

    public DateTime? LastUpdateState { get; set; }

    public string? GroupType { get; set; }

    public long? ButtonTrackingId { get; set; }

    public long? DeviceId { get; set; }

    public long? TrackingTypeId { get; set; }

    public virtual ButtonTracking? ButtonTracking { get; set; }

    public virtual Device? Device { get; set; }

    public virtual ICollection<MapControlButton> MapControlButtonSourceButtons { get; set; } = new List<MapControlButton>();

    public virtual ICollection<MapControlButton> MapControlButtonTargetButtons { get; set; } = new List<MapControlButton>();

    public virtual NvButtonTrackingType? TrackingType { get; set; }
}
