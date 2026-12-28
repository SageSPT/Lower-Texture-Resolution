using UnityEngine;

namespace LowerTextureResolution.Client;

internal static class TextureLimit
{
    private const int LowestQuality = 3;
    private const float CheckInterval = 1f;

    private static int? _original;
    private static float _nextCheck;

    public static void Update(bool active)
    {
        if (!active)
        {
            Restore();
            return;
        }

        if (Time.unscaledTime < _nextCheck)
        {
            return;
        }
        _nextCheck = Time.unscaledTime + CheckInterval;

        if (_original == null)
        {
            _original = QualitySettings.globalTextureMipmapLimit;
            Plugin.LogDebug("texture limit " + _original + " to " + LowestQuality + ", textures use " + UsedMegabytes() + " MB");
        }
        Lower();
    }

    public static void QualityChanged()
    {
        if (_original == null)
        {
            return;
        }
        _original = QualitySettings.globalTextureMipmapLimit;
        Lower();
    }

    public static ulong UsedMegabytes()
    {
        return Texture.currentTextureMemory / (1024 * 1024);
    }

    private static void Lower()
    {
        if (QualitySettings.globalTextureMipmapLimit < LowestQuality)
        {
            QualitySettings.globalTextureMipmapLimit = LowestQuality;
        }
    }

    private static void Restore()
    {
        _nextCheck = 0f;
        if (_original == null)
        {
            return;
        }
        QualitySettings.globalTextureMipmapLimit = _original.Value;
        Plugin.LogDebug("texture limit back to " + _original);
        _original = null;
    }
}
