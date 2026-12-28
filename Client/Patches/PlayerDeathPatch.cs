using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class PlayerDeathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.OnDead));
    }

    [PatchPrefix]
    private static void Prefix(Player __instance, EDamageType damageType)
    {
        try
        {
            Characters.Died(__instance, damageType);
        }
        catch (Exception error)
        {
            Plugin.Log.LogError("the kill effect failed: " + error);
        }
    }
}
