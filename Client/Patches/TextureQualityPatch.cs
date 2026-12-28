using System.Reflection;
using EFT.Settings.Graphics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace LowerTextureResolution.Client;

internal class TextureQualityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsController), nameof(GraphicsSettingsController.ChangeTexturesQuality));
    }

    [PatchPostfix]
    private static void Postfix()
    {
        TextureLimit.QualityChanged();
    }
}
