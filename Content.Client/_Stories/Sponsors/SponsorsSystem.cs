using System.Diagnostics.CodeAnalysis;
using Content.Shared._Stories.Sponsors;
using Robust.Shared.Network;

namespace Content.Client._Stories.Sponsors;

public sealed partial class SponsorsSystem : SharedSponsorsSystem
{
    [Dependency] private SponsorsManager _sponsorsManager = default!;

    public bool TryGetInfo([NotNullWhen(true)] out SponsorInfo? sponsor)
    {
        return _sponsorsManager.TryGetInfo(out sponsor);
    }

    public override bool TryGetInfo(NetUserId userId, [NotNullWhen(true)] out SponsorInfo? sponsor)
    {
        return _sponsorsManager.TryGetInfo(userId, out sponsor);
    }
}
