using System.Runtime.InteropServices.JavaScript;
using Content.Client._RMC14.Ticket.UI;
using Content.Client.Popups;
using Content.Shared._RMC14.Ticket;
using Content.Shared.Popups;
using Robust.Client.Player;
using Robust.Shared.Network;
using Robust.Shared.Player;
using Robust.Shared.Utility;

namespace Content.Client._RMC14.Ticket;

public sealed class RMCTicketSystem : SharedRMCTicketSystem
{
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly PopupSystem _popup = default!;


    private ICommonSession _playerSession = default!;

    private TicketWindow?  _ticketWindow;
    public override void Initialize()
    {
        base.Initialize();

        SubscribeAllEvent<OpenTicketWindowEvent>(OnOpenTicketWindow);
    }

    private void OnOpenTicketWindow(OpenTicketWindowEvent ev)
    {
        OpenWindow();
    }

    private void OpenWindow()
    {
        // just UI handling
        if (_ticketWindow != null)
        {
            if (_ticketWindow.PoppedOut)
            {
                _popup.PopupCursor("The window is popped out...", PopupType.MediumCaution);
                return;
            }
            _ticketWindow.OpenCentered();
            return;
        }

        if (_ticketWindow == null)
        {
            _ticketWindow = new TicketWindow();
            _ticketWindow.OpenCentered();
            if (_player.LocalSession  == null)
            {
                _ticketWindow.Close();
                return;
            }

            _playerSession = _player.LocalSession;
        }
        _ticketWindow.OnFinalClose += () => _ticketWindow = null;

        _ticketWindow.TotalPopout.OnPressed += _ =>
        {
            _ticketWindow.TotalPopout.Visible = false;
            _ticketWindow.TotalClose.Visible = false;
            _ticketWindow.PopOut();
        };
        _ticketWindow.TotalClose.OnPressed += _ =>
        {
            _ticketWindow.Close();
        };

        _ticketWindow.ContentsPanel.Margin = new Thickness(0);
        _ticketWindow.HeaderPanel.Visible = false;
        _ticketWindow.HeaderPanel.SetHeight = 38;

        // only use _ticketWindow.Contents ->

        _ticketWindow.SendMessageBox.OnTextEntered += _ =>
        {
            CreateMessage(_ticketWindow.SendMessageBox.Text);
        };
        //

        // Handling of Forms

        _ticketWindow.a.OnPressed += _ =>
        {

        };

        _ticketWindow.b.OnPressed += _ =>
        {

        };

        _ticketWindow
    }

    private void ReceiveRemoteMessage(/*RMCTicketMessageShared message*/ string message)
    {
        if (_ticketWindow == null)
            return;

        var formatted = new FormattedMessage(1);
        // formatted.AddMarkupOrThrow($"[color=gray]{message.Date.ToShortTimeString()}[/color] {message.Message}");
        formatted.AddMarkupOrThrow($"[color=gray]date[/color] {message}");
        _ticketWindow.TextOutput.AddMessage(formatted);
    }

    private void ReceiveLocalMessage(/*RMCTicketMessageShared message*/ string message)
    {
        if (_ticketWindow == null)
            return;

        var formatted = new FormattedMessage(1);
        // formatted.AddMarkupOrThrow($"[color=gray]{message.Date.ToShortTimeString()}[/color] {message.Message}");
        formatted.AddMarkupOrThrow($"[color=gray]{DateTime.Now}[/color] [color=#3F8F8D]{_playerSession.Name}[/color] {message}");
        _ticketWindow.TextOutput.AddMessage(formatted);
    }

    private void CreateMessage(string message)
    {
        if (_ticketWindow == null)
            return;

        //Just raise an event with the message, handle the logic on the server cause we don't trust the client.
        ReceiveLocalMessage(message);
        // RaiseNetworkEvent();
    }
}

// using Content.Shared._RMC14.VendorLoadout;
//
// namespace Content.Client._RMC14.VendorLoadout;
//
// public sealed class RMCVendorLoadoutSystem : SharedRMCVendorLoadoutSystem
// {
//     private readonly List<RMCVendorLoadoutDef> Loadouts = new();
//
//     public override void Initialize()
//     {
//         base.Initialize();
//
//         SubscribeNetworkEvent<RMCVendorLoadoutsServerEvent>(OnLoadouts);
//     }
//
//     private void OnLoadouts(RMCVendorLoadoutsServerEvent ev)
//     {
//         Loadouts.Clear();
//         Loadouts.AddRange(ev.Loadouts);
//     }
// }
