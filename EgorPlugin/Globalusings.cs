global using MapEvents = Exiled.Events.Handlers.Map;
global using ItemEvents = Exiled.Events.Handlers.Item;
global using ServerEvents = Exiled.Events.Handlers.Server;
global using SchematicEvents = ProjectMER.Events.Handlers;
global using Player = Exiled.API.Features.Player;
global using Log = Exiled.API.Features.Log;
global using PlayerEvents = Exiled.Events.Handlers.Player;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.CustomItems.API.Features;

namespace EgorPlugin;

class GlobalProjectFunctions()
{
    public static float Clamp(float value, float min, float max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public static bool IsUsableScp(Pickup pickup)
    {
        return pickup.Type is ItemType.SCP500 or ItemType.SCP207 or ItemType.SCP018 or ItemType.SCP268 or ItemType.SCP330 or ItemType.SCP2176 or ItemType.SCP244a or ItemType.SCP244b or ItemType.SCP1853 or ItemType.SCP1576 or ItemType.SCP1344 or ItemType.GunSCP127 or ItemType.SCP1509;
    }

    public static bool IsUsableCustomScp(Pickup pickup)
    {
        return CustomItem.TryGet(1, out _);
    }
}