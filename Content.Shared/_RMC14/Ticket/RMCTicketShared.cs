using System.ComponentModel;
using Content.Shared.Database;
using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Ticket;

[Serializable, NetSerializable]
public sealed record RMCTicketShared(
    Guid TicketId,
    string Subject,
    string Description,
    List<TicketType> Types,
    TicketPriority Priority,
    TicketResolution Resolution,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime ResolvedAt,
    List<string> PlayerNames,
    List<Guid> PlayerIds,
    List<Guid> AgentIds,
    List<RMCTicketMessageShared> Messages
    );
