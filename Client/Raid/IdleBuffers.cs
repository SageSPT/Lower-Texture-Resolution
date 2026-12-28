using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using RenderStackStructure.Core;
using RenderStackStructure.TAA;
using UnityEngine;

namespace LowerTextureResolution.Client;

internal static class IdleBuffers
{
    private const float CheckInterval = 1f;
    private const float QuietTime = 5f;
    private const string EffectName = "ImgEffectsTex";
    private const string HistoryName = "Temporal Anti-aliasing History";
    private const string ScopeCamera = "OpticCamera";

    private static readonly HashSet<IntPtr> InUse = new HashSet<IntPtr>();
    private static float _nextCheck;
    private static float _freeAt;
    private static int _cameras;

    public static void Update()
    {
        if (Time.unscaledTime < _nextCheck || !RenderStackInstance.IsInitialized)
        {
            return;
        }
        _nextCheck = Time.unscaledTime + CheckInterval;

        int cameras = CountCameras();
        if (cameras != _cameras)
        {
            _cameras = cameras;
            _freeAt = Time.unscaledTime + QuietTime;
        }
        if (Time.unscaledTime >= _freeAt)
        {
            _freeAt = float.MaxValue;
            Free();
        }
    }

    public static void Reset()
    {
        _cameras = 0;
    }

    private static int CountCameras()
    {
        HashCode code = new HashCode();
        Il2CppSystem.Collections.Generic.List<CameraRenderer> renderers = RenderStackInstance.Instance._renderers;
        for (int i = 0; i < renderers.Count; i++)
        {
            Camera camera = renderers[i].Camera;
            code.Add(renderers[i].Pointer);
            code.Add(camera != null && camera.isActiveAndEnabled);
        }
        return code.ToHashCode();
    }

    private static void Free()
    {
        InUse.Clear();
        Il2CppSystem.Collections.Generic.List<CameraRenderer> renderers = RenderStackInstance.Instance._renderers;
        for (int i = 0; i < renderers.Count; i++)
        {
            Camera camera = renderers[i].Camera;
            if (camera != null && (camera.isActiveAndEnabled || renderers[i].CameraType.name == ScopeCamera))
            {
                Keep(renderers[i]);
            }
        }

        int count = 0;
        long pixels = 0;
        foreach (RenderTexture buffer in Resources.FindObjectsOfTypeAll<RenderTexture>())
        {
            if (InUse.Contains(buffer.Pointer) || !buffer.IsCreated())
            {
                continue;
            }
            string name = buffer.name;
            if (name.StartsWith(EffectName, StringComparison.Ordinal) || name.StartsWith(HistoryName, StringComparison.Ordinal))
            {
                buffer.Release();
                count++;
                pixels += (long)buffer.width * buffer.height;
            }
        }
        Plugin.LogDebug("freed " + count + " unused screen buffers, " + (pixels / 1000000f).ToString("0.0") + " million pixels");
    }

    private static void Keep(CameraRenderer renderer)
    {
        var effects = renderer._imageEffects;
        if (effects != null)
        {
            Keep(effects._tex1);
            Keep(effects._tex2);
        }

        TemporalAntialiasing smoothing = renderer._antialiasing == null ? null : renderer._antialiasing.TryCast<TemporalAntialiasing>();
        Il2CppReferenceArray<RenderTexture> history = smoothing == null ? null : smoothing._historyTextures;
        if (history == null)
        {
            return;
        }
        for (int i = 0; i < history.Length; i++)
        {
            Keep(history[i]);
        }
    }

    private static void Keep(RenderTexture buffer)
    {
        if (buffer != null)
        {
            InUse.Add(buffer.Pointer);
        }
    }
}
