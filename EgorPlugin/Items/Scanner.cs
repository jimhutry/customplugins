using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Spawn;
using Exiled.CustomItems.API.EventArgs;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Item;
using Exiled.Events.EventArgs.Player;
using HUD;
using MEC;
using UnityEngine;
using static EgorPlugin.GlobalProjectFunctions;

namespace EgorPlugin.Items;

[CustomItem(ItemType.KeycardChaosInsurgency)]
public class Scanner : CustomItem
{
    public override uint Id { get; set; } = 1997;
    public override string Name { get; set; } = "\uf030 Сканнер";
    public override string Description { get; set; } = "Анализ ближайших SCP объектов.";
    public override float Weight { get; set; } = 10;
    public override SpawnProperties? SpawnProperties { get; set; }
    private Dictionary<Player, List<bool>> _putons = [];
    public override Vector3 Scale { get; set; } = new(1.7f, 2.2f, 1.7f);

    protected override void SubscribeEvents()
    {
        ItemEvents.InspectingItem += InspectingItem; 
        PlayerEvents.ChangingItem += ChangingItem;
    }
    protected override void UnsubscribeEvents()
    {
        ItemEvents.InspectingItem -= InspectingItem;
        PlayerEvents.ChangingItem -= ChangingItem;
    }
    protected override void OnAcquired(Player player, Item item, bool displayMessage)
    {
        player.ShowHint($"Вы подобрали <color=#bf93e6><b>{Name}</b></color>!");
        if (_putons.ContainsKey(player)) return;
        _putons[player] = new List<bool>
        {
            [0] = false,
            [1] = true
        };
    }
    private void ChangingItem(ChangingItemEventArgs ev)
    {
        if (!TryGet(ev.Item, out _))
        {
            _putons[ev.Player][0] = false;
            Timing.KillCoroutines(nameof(ScanningCoroutine) + ev.Player.Nickname);
            return;
        }
        if (!_putons[ev.Player][0])
        {
            ev.Player.ShowHint($"{Name} выключен. Для активации нажмите клавишу <b>T</b> на панели...", 3.5f);
            return;
        }
        ev.Player.ShowHint(
            _putons[ev.Player][1]
                ? $"Вы взяли в руки <color=#bf93e6><b>{Name}</b></color>.\nТекущий режим обнаружения: <color=#ff0000><b>живые SCP</b></color>."
                : $"Вы взяли в руки <color=#bf93e6><b>{Name}</b></color>.\nТекущий режим обнаружения: <color=#bf9952><b>карманные SCP</b></color>.",
            5);
    }

    protected override void OnDroppingItem(DroppingItemEventArgs ev)
    {
        if (!TryGet(ev.Item, out _)) return;
        
        // если игрок не пытается активировать предмет, то он выпадает.
        if (!ev.IsThrown)
        {
            _putons[ev.Player][0] = false;
            Timing.KillCoroutines(nameof(ScanningCoroutine) + ev.Player.Nickname);
            ev.Player.ShowHint($"Вы выбросили <color=#bf93e6><b>{Name}</b></color>.");
            return;
        }
        // если игрок пытается активировать, то происходит переключение с последующей активацией
        ev.IsAllowed = false;
        _putons[ev.Player][0] = !_putons[ev.Player][0];
        ev.Player.ShowHint(_putons[ev.Player][0]
                ? $"Вы активировали <color=#bf93e6><b>{Name}</b></color>."
                : $"Вы выключили <color=#bf93e6><b>{Name}</b></color>." +
                  (_putons[ev.Player][1]
                      ? "\nТекущий режим обнаружения: <color=#ff0000><b>живые SCP</b></color>."
                      : "\nТекущий режим обнаружения: <color=#bf9952><b>карманные SCP</b></color>."),
            5);
        switch (_putons[ev.Player][0])
        {
            case true:
                Timing.RunCoroutine(ScanningCoroutine(_putons[ev.Player][1], ev.Player));
                return;
            case false:
                Timing.KillCoroutines(nameof(ScanningCoroutine) + ev.Player.Nickname);
                return;
        }
    }

    protected override void OnOwnerChangingRole(OwnerChangingRoleEventArgs ev)
    {
        Timing.KillCoroutines(nameof(ScanningCoroutine) + ev.Player.Nickname);
        _putons.Remove(ev.Player);
    }

    protected override void ShowPickedUpMessage(Player player) { }
    protected override void ShowSelectedMessage(Player player) { }
    private void InspectingItem(InspectingItemEventArgs ev)
    {
        ev.IsAllowed = false;
        if (!_putons[ev.Player][0])
        {
            ev.Player.ShowHint($"Сначала активируйте <color=#bf93e6><b>{Name}</b></color>!");
            return;
        }
        _putons[ev.Player][1] = !_putons[ev.Player][1];
        ev.Player.ShowHint($"Вы переключили режим обнаружения <color=#bf93e6><b>{Name}а!</b></color>"+ 
                           (_putons[ev.Player][1] 
                               ? "\nТекущий режим обнаружения: <color=#ff0000><b>живые SCP</b></color>." 
                               : "\nТекущий режим обнаружения: <color=#bf9952><b>карманные SCP</b></color>."), 5);
    }

    private IEnumerator<float> ScanningCoroutine(bool mode, Player player)
    {
        yield return Timing.WaitForSeconds(3f);
        switch (mode)
        {
            case true:
            {
                while (_putons[player][0]) 
                {
                    var sb = new StringBuilder();
                    foreach (var scp in Player.List.Where(player1 => player1.IsScp))
                    {
                        var dist = Vector3.Distance(player.Transform.position, scp.Transform.position);
                        if (dist < 100)
                        {
                            sb.Append($"\n{scp.Role.Name} - {dist}");
                        }
                    }
                    player.ShowHint("Результат сканирования живых SCP объектов:" + sb);
                    yield return Timing.WaitForSeconds(3f);
                }
                break;
            }
            case false:
                while (_putons[player][0]) 
                {
                    var sb = new StringBuilder();
                    foreach (var scp in Pickup.List.Where(IsUsableScp))
                    {
                        var dist = Vector3.Distance(player.Transform.position, scp.Transform.position);
                        if (dist < 20)
                        {
                            sb.Append($"\n{scp.Base.name} - {dist}");
                        }
                    }
                    player.ShowHint("Результат сканирования карманных SCP объектов:" + sb);
                    yield return Timing.WaitForSeconds(5f);
                }
                break;
        }
    }
}