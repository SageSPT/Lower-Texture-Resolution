using RenderStackStructure.Core;
using RenderStackStructure.DistantShadowsStructure;
using RenderStackStructure.PrecipitationOcclusionStructure;
using UnityEngine;

namespace LowerTextureResolution.Client;

internal static class SmallerMaps
{
    private const int LargestSize = 2048;
    private const float CheckInterval = 1f;

    private static DistantShadowsProfile _shadowProfile;
    private static int _shadowSize;
    private static int _rainSize;
    private static float _nextCheck;

    public static void Update()
    {
        if (Time.unscaledTime < _nextCheck)
        {
            return;
        }
        _nextCheck = Time.unscaledTime + CheckInterval;

        DistantShadows shadows = Find<DistantShadows>();
        if (shadows != null && shadows.Profile != null && shadows.Profile._resolution > LargestSize)
        {
            _shadowProfile = shadows.Profile;
            _shadowSize = _shadowProfile._resolution;
            ResizeShadows(shadows, LargestSize);
        }

        PrecipitationOcclusion rain = Find<PrecipitationOcclusion>();
        if (rain != null && rain._target != null && rain._mesh != null && rain._target.width > LargestSize)
        {
            _rainSize = rain._target.width;
            ResizeRain(rain, LargestSize);
        }
    }

    public static void Stop()
    {
        _nextCheck = 0f;
        if (_shadowSize > 0)
        {
            if (_shadowProfile != null)
            {
                ResizeShadows(Find<DistantShadows>(), _shadowSize);
            }
            _shadowProfile = null;
            _shadowSize = 0;
        }

        if (_rainSize > 0)
        {
            PrecipitationOcclusion rain = Find<PrecipitationOcclusion>();
            if (rain != null && rain._target != null)
            {
                ResizeRain(rain, _rainSize);
            }
            _rainSize = 0;
        }
    }

    private static void ResizeShadows(DistantShadows shadows, int size)
    {
        Plugin.LogDebug("distant shadows " + _shadowProfile._resolution + " to " + size);
        _shadowProfile._resolution = size;
        if (shadows != null)
        {
            shadows.Suspend();
            shadows.Release();
        }
    }

    private static void ResizeRain(PrecipitationOcclusion rain, int size)
    {
        RenderTexture target = rain._target;
        Plugin.LogDebug("rain cover " + target.width + " to " + size);
        target.Release();
        target.width = size;
        target.height = size;
        target.Create();
        if (rain._mesh != null)
        {
            rain.Enable = true;
        }
    }

    private static T Find<T>() where T : Il2CppSystem.Object
    {
        if (!RenderStackInstance.IsInitialized)
        {
            return null;
        }
        Il2CppSystem.Collections.Generic.List<IFeature> features = RenderStackInstance.Instance._features._features;
        for (int i = 0; i < features.Count; i++)
        {
            T feature = features[i].TryCast<T>();
            if (feature != null)
            {
                return feature;
            }
        }
        return null;
    }
}
