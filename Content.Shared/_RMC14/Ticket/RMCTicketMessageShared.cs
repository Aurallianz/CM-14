using Robust.Shared.Serialization;

namespace Content.Shared._RMC14.Ticket;

[Serializable, NetSerializable]
public sealed record RMCTicketMessageShared (
    Guid PlayerId,
    string PlayerName,
    Guid TicketId,
    RMCTicketShared? RMCTicket,
    DateTime Date,
    string Message
    );
