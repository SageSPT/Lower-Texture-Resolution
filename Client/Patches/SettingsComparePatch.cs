using System.Reflection;
using EFT.UI.Settings;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class SettingsComparePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SettingsScreen.SettingsScreenController.SettingsGroups),
            nameof(SettingsScreen.SettingsScreenController.SettingsGroups.HasSameSettings));
    }

    [PatchPostfix]
    private static void Postfix(ref bool __result)
    {
        if (TextureRow.HasEdit)
        {
            __result = false;
        }
    }
}
