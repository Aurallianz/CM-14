using Content.Shared._RMC14.Ticket;
using Content.Shared.Administration;
using Robust.Shared.Console;
using Robust.Shared.Network;

namespace Content.Client.Commands;

[AnyCommand]
public sealed class OpenTicketsCommand : LocalizedCommands
{
    [Dependency] private readonly EntityManager _entity = default!;
    public override string Command => "OpenTickets";

    public override string Help => LocalizationManager.GetString($"cmd-{Command}-help", ("command", Command));

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length >= 2)
        {
            shell.WriteLine(Help);
            return;
        }
        if (args.Length == 0)
        {
            var ev = new OpenTicketWindowEvent();
            _entity.EventBus.RaiseEvent(EventSource.All, ev);
        }
    }
}
