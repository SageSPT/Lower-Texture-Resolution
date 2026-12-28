using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace LowerTextureResolution.Client;

internal static class Characters
{
    private const int FramesBetweenSearches = 15;

    private static readonly Dictionary<IntPtr, Character> Known = new Dictionary<IntPtr, Character>();
    private static readonly List<IntPtr> Order = new List<IntPtr>();
    private static int _next;

    public static void Update(GameWorld world)
    {
        if (Time.frameCount % FramesBetweenSearches == 0)
        {
            Search(world);
        }

        if (Order.Count > 0)
        {
            _next = (_next + 1) % Order.Count;
            Known[Order[_next]].Update();
        }
    }

    public static void Draw(CommandBuffer buffer, Material paint)
    {
        foreach (Character character in Known.Values)
        {
            character.Draw(buffer, paint);
        }
    }

    public static void Died(Player player, EDamageType damageType)
    {
        if (!Known.TryGetValue(player.Pointer, out Character character))
        {
            return;
        }

        character.FindParts();
        character.Dead = true;
        if (player.IsYourPlayer)
        {
            return;
        }

        if (Settings.Dismember.Value && KillingShot.TryFindBone(player, damageType, out Transform bone, out Vector3 direction))
        {
            BurstPart(bone, direction);
            character.Sever(bone);
            Plugin.LogDebug("shot off " + bone.name);
        }
        else if (Settings.ShatterEnemies.Value)
        {
            Object.Instantiate(PaintAssets.Shards, player.Position + Vector3.up * 0.9f, Quaternion.identity);
        }
    }

    public static void Clear()
    {
        foreach (Character character in Known.Values)
        {
            character.Restore();
        }
        Known.Clear();
        Order.Clear();
        _next = 0;
    }

    private static void BurstPart(Transform bone, Vector3 direction)
    {
        Quaternion rotation = Quaternion.LookRotation(direction);
        foreach (BodyPartCollider part in bone.GetComponentsInChildren<BodyPartCollider>())
        {
            if (part.transform == bone || part.BodyPartType != EBodyPart.Head)
            {
                Collider collider = part.GetComponent<Collider>();
                Vector3 position = collider != null && collider.enabled ? collider.bounds.center : part.transform.position;
                Object.Instantiate(PaintAssets.PartShards, position, rotation);
            }
        }
    }

    private static void Search(GameWorld world)
    {
        for (int i = Order.Count - 1; i >= 0; i--)
        {
            if (!Known[Order[i]].Exists)
            {
                Known[Order[i]].Restore();
                Known.Remove(Order[i]);
                Order.RemoveAt(i);
            }
        }

        Il2CppSystem.Collections.Generic.List<Player> players = world.AllAlivePlayersList;
        for (int i = 0; i < players.Count; i++)
        {
            Player player = players[i];
            if (player == null || player.PlayerBody == null || Known.ContainsKey(player.Pointer))
            {
                continue;
            }
            Character character = new Character(player);
            character.FindParts();
            Known.Add(player.Pointer, character);
            Order.Add(player.Pointer);
        }
    }
}
