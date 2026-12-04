using Content.Shared._RMC14.Ticket;

namespace Content.Server._RMC14.Ticket;

public sealed class RMCTicketSystem : SharedRMCTicketSystem
{

}

// using System.Collections.Concurrent;
// using System.Linq;
// using System.Threading;
// using System.Threading.Tasks;
// using Content.Server.Database;
// using Content.Shared._RMC14.VendorLoadout;
// using Content.Shared._RMC14.Vendors;
// using Robust.Shared.Asynchronous;
// using Robust.Shared.Network;
// using Robust.Shared.Player;
// using Robust.Shared.Prototypes;
//
// namespace Content.Server._RMC14.VendorLoadout;
//
// public sealed class RMCVendorLoadoutSystem : SharedRMCVendorLoadoutSystem
// {
//     [Dependency] private readonly IServerDbManager _db = default!;
//     [Dependency] private readonly SharedCMAutomatedVendorSystem _rmcAutomatedVendor = default!;
//     [Dependency] private readonly UserDbDataManager _userDb = default!;
//     [Dependency] private readonly ITaskManager _task = default!;
//
//     private const int MaxItems = 50;
//
//     private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<int, RMCVendorLoadout>> _loadouts = new();
//
//     public override void Initialize()
//     {
//         base.Initialize();
//
//         Subs.BuiEvents<CMAutomatedVendorComponent>(CMAutomatedVendorUI.Key,
//             subs =>
//             {
//                 subs.Event<RMCVendorLoadoutCreateEvent>(OnCreate);
//                 subs.Event<RMCVendorLoadoutDeleteEvent>(OnDelete);
//                 subs.Event<RMCVendorLoadoutUseEvent>(OnUse);
//             });
//
//         _userDb.AddOnLoadPlayer(OnLoadPlayer);
//         _userDb.AddOnFinishLoad(OnFinishLoad);
//         _userDb.AddOnPlayerDisconnect(OnPlayerDisconnect);
//     }
//
//     private void OnCreate(Entity<CMAutomatedVendorComponent> ent, ref RMCVendorLoadoutCreateEvent args)
//     {
//         CreateLoadout(ent, args);
//     }
//
//     private void OnDelete(Entity<CMAutomatedVendorComponent> ent, ref RMCVendorLoadoutDeleteEvent args)
//     {
//         DeleteLoadout(args);
//     }
//
//     private void OnUse(Entity<CMAutomatedVendorComponent> ent, ref RMCVendorLoadoutUseEvent args)
//     {
//         if (!TryComp(args.Actor, out ActorComponent? actor))
//             return;
//
//         if (!TryPrototype(ent, out var prototype))
//             return;
//
//         if (!_loadouts.TryGetValue(actor.PlayerSession.UserId, out var loadouts))
//             return;
//
//         if (!loadouts.TryGetValue(args.Id, out var loadout))
//         {
//             Log.Error($"Could not find loadout for player {actor.PlayerSession.Name} with id {args.Id}");
//             return;
//         }
//
//         if (loadout.VendorId != prototype.ID)
//         {
//             Log.Error($"Player {actor.PlayerSession.Name} tried to vend loadout with id {args.Id} and vendor id {loadout.VendorId} from vendor with id {prototype.ID}");
//             return;
//         }
//
//         if (loadout.ItemIds.Count > 25)
//         {
//             Log.Error($"Player {actor.PlayerSession.Name} tried to vend loadout with id {args.Id} that has more than {MaxItems} items: {loadout.ItemIds.Count}");
//             return;
//         }
//
//         foreach (var id in loadout.ItemIds)
//         {
//             foreach (var section in ent.Comp.Sections)
//             {
//                 foreach (var entry in section.Entries)
//                 {
//                     if (entry.Id != id)
//                         continue;
//
//                     // TODO RMC14 VEND ITEM AND SUBTRACT POINTS AND VALIDATE REMAINING POINTS
//                 }
//             }
//         }
//     }
//
//     private async Task OnLoadPlayer(ICommonSession player, CancellationToken cancel)
//     {
//         var loadouts = await _db.GetVendorLoadouts(player.UserId);
//         _loadouts[player.UserId] = new ConcurrentDictionary<int, RMCVendorLoadout>(loadouts.ToDictionary(x => x.Id, x => x));
//     }
//
//     private void OnFinishLoad(ICommonSession player)
//     {
//         SendData(player.UserId);
//     }
//
//     private void OnPlayerDisconnect(ICommonSession player)
//     {
//         _loadouts.TryRemove(player.UserId, out _);
//     }
//
//     private void SendData(NetUserId player)
//     {
//         _task.RunOnMainThread(() =>
//         {
//             if (!_loadouts.TryGetValue(player, out var loadouts))
//                 return;
//
//             RaiseNetworkEvent(new RMCVendorLoadoutsServerEvent(loadouts.Select(kvp =>
//                     new RMCVendorLoadoutDef(kvp.Value.Id,
//                         kvp.Value.VendorId,
//                         kvp.Value.ItemIds.Select(x => new EntProtoId(x)).ToList()))
//                 .ToList()));
//         });
//     }
//
//     private async void CreateLoadout(Entity<CMAutomatedVendorComponent> ent, RMCVendorLoadoutCreateEvent args)
//     {
//         try
//         {
//             if (!TryComp(args.Actor, out ActorComponent? actor))
//                 return;
//
//             if (!TryPrototype(ent, out var prototype))
//                 return;
//
//             if (args.Items.Count > MaxItems)
//             {
//                 Log.Error($"Player {actor.PlayerSession.Name} tried to create loadout that has more than {MaxItems} items: {args.Items.Count}");
//                 return;
//             }
//
//             foreach (var item in args.Items)
//             {
//                 var any = ent.Comp.Sections.Any(s => s.Entries.Any(e => e.Id == item));
//                 if (!any)
//                 {
//                     Log.Error($"Player {actor.PlayerSession.Name} tried to create a loadout for vendor {prototype.ID} with invalid item {item}");
//                     return;
//                 }
//             }
//
//             var userId = actor.PlayerSession.UserId;
//             var loadout = await _db.CreateVendorLoadout(userId, prototype.ID, args.Items.Select(i => i.Id).ToList());
//             if (!_loadouts.TryGetValue(userId, out var loadouts))
//                 return;
//
//             loadouts[loadout.Id] = loadout;
//             SendData(userId);
//         }
//         catch (Exception e)
//         {
//             Log.Error($"Error creating loadout for entity {args.Actor} and items {string.Join(", ", args.Items)}\n{e}");
//         }
//     }
//
//     private async void DeleteLoadout(RMCVendorLoadoutDeleteEvent args)
//     {
//         try
//         {
//             if (!TryComp(args.Actor, out ActorComponent? actor))
//                 return;
//
//             var userId = actor.PlayerSession.UserId;
//             await _db.DeleteVendorLoadout(userId, args.Id);
//             if (!_loadouts.TryGetValue(userId, out var loadouts))
//                 return;
//
//             loadouts.TryRemove(args.Id, out _);
//             SendData(userId);
//         }
//         catch (Exception e)
//         {
//             Log.Error($"Error deleting loadout {args.Id} for entity {args.Actor}\n{e}");
//         }
//     }
// }
