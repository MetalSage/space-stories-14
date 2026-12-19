using System.Diagnostics.CodeAnalysis;
using Robust.Shared.Network;

namespace Content.Shared._Stories.Sponsors;

public abstract class SharedSponsorsSystem : EntitySystem
{
    public abstract bool TryGetInfo(NetUserId userId, [NotNullWhen(true)] out SponsorInfo? sponsor);
}
