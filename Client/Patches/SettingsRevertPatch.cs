using System.Reflection;
using EFT.UI.Settings;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class SettingsRevertPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SettingsScreen.SettingsScreenController), nameof(SettingsScreen.SettingsScreenController.ApplyOldSettings));
    }

    [PatchPostfix]
    private static void Postfix()
    {
        TextureRow.Revert();
    }
}
