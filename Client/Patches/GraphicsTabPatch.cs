using System.Reflection;
using EFT.UI.Settings;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class GraphicsTabPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsTab), nameof(GraphicsSettingsTab.ShowTextureQuality));
    }

    [PatchPostfix]
    private static void Postfix(GraphicsSettingsTab __instance)
    {
        TextureRow.Add(__instance);
    }
}
