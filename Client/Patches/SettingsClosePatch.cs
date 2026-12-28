using System.Reflection;
using EFT.UI.Settings;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class SettingsClosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SettingsScreen), nameof(SettingsScreen.Close));
    }

    [PatchPostfix]
    private static void Postfix()
    {
        TextureRow.Close();
    }
}
