using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace LowerTextureResolution.Client;

internal class PreviewSizePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CameraImage), nameof(CameraImage.RecreateTexture));
    }

    [PatchPostfix]
    private static void Postfix(CameraImage __instance)
    {
        RenderTexture picture = __instance._renderTexture;
        if (!Settings.Enabled.Value || picture == null)
        {
            return;
        }

        float scale = Mathf.Sqrt((float)Screen.width * Screen.height / ((float)picture.width * picture.height));
        if (scale >= 1f)
        {
            return;
        }

        int width = Mathf.RoundToInt(picture.width * scale);
        int height = Mathf.RoundToInt(picture.height * scale);
        Plugin.LogDebug("character picture " + picture.width + "x" + picture.height + " to " + width + "x" + height);
        picture.Release();
        picture.width = width;
        picture.height = height;
    }
}
