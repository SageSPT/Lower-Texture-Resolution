using System;
using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace LowerTextureResolution.Client;

internal static class Painter
{
    private const int LightPass = 0;
    private const int WorldPass = 1;
    private const int BaseLightPass = 4;
    private const string PreviewCamera = "PreviewCamera";

    private static readonly int Brightness = Shader.PropertyToID("_Brightness");
    private static readonly Dictionary<IntPtr, Camera> Cameras = new Dictionary<IntPtr, Camera>();
    private static CommandBuffer _early;
    private static CommandBuffer _late;
    private static Il2CppStructArray<RenderTargetIdentifier> _surface;
    private static Il2CppStructArray<RenderTargetIdentifier> _surfaceAndLight;
    private static bool _active;

    public static void Draw(GameWorld world)
    {
        if (!_active)
        {
            Start();
        }

        AddCameras();
        Characters.Update(world);

        PaintAssets.Paint.SetFloat(Brightness, Settings.Brightness.Value);

        _late.Clear();
        _late.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
        _late.DrawProcedural(Matrix4x4.identity, PaintAssets.Paint, BaseLightPass, MeshTopology.Triangles, 3);
        PaintWorld(_late);
        _late.SetRenderTarget(_surfaceAndLight, BuiltinRenderTextureType.None);
        Characters.Draw(_late, PaintAssets.Paint);
    }

    public static void Stop()
    {
        if (!_active)
        {
            return;
        }
        _active = false;

        foreach (Camera camera in Cameras.Values)
        {
            if (camera != null)
            {
                camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, _early);
                camera.RemoveCommandBuffer(CameraEvent.BeforeLighting, _late);
            }
        }
        Cameras.Clear();
        Characters.Clear();
        NormalMaps.Restore();
    }

    private static void Start()
    {
        _active = true;
        if (_early == null)
        {
            Prepare();
        }
        NormalMaps.Flatten();
        Plugin.LogDebug("painting, textures use " + TextureLimit.UsedMegabytes() + " MB");
    }

    private static void Prepare()
    {
        _surface = new Il2CppStructArray<RenderTargetIdentifier>(2);
        _surface[0] = BuiltinRenderTextureType.GBuffer0;
        _surface[1] = BuiltinRenderTextureType.GBuffer1;

        _surfaceAndLight = new Il2CppStructArray<RenderTargetIdentifier>(3);
        _surfaceAndLight[0] = BuiltinRenderTextureType.GBuffer0;
        _surfaceAndLight[1] = BuiltinRenderTextureType.GBuffer1;
        _surfaceAndLight[2] = BuiltinRenderTextureType.CameraTarget;

        _early = new CommandBuffer { name = "Lower texture resolution light" };
        _early.SetGlobalTexture("_LowerTextureResolutionAlbedo", BuiltinRenderTextureType.GBuffer0);
        _early.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
        _early.DrawProcedural(Matrix4x4.identity, PaintAssets.Paint, LightPass, MeshTopology.Triangles, 3);
        PaintWorld(_early);

        _late = new CommandBuffer { name = "Lower texture resolution" };
    }

    private static void PaintWorld(CommandBuffer buffer)
    {
        buffer.SetRenderTarget(_surface, BuiltinRenderTextureType.CameraTarget);
        buffer.DrawProcedural(Matrix4x4.identity, PaintAssets.Paint, WorldPass, MeshTopology.Triangles, 3);
    }

    private static void AddCameras()
    {
        if (!RenderStackInstance.IsInitialized)
        {
            return;
        }

        Il2CppSystem.Collections.Generic.List<CameraRenderer> renderers = RenderStackInstance.Instance._renderers;
        for (int i = 0; i < renderers.Count; i++)
        {
            Camera camera = renderers[i].Camera;
            if (camera == null || Cameras.ContainsKey(camera.Pointer) || renderers[i].CameraType.name == PreviewCamera)
            {
                continue;
            }
            Cameras.Add(camera.Pointer, camera);
            camera.AddCommandBuffer(CameraEvent.BeforeReflections, _early);
            camera.AddCommandBuffer(CameraEvent.BeforeLighting, _late);
            Plugin.LogDebug("painting for " + camera.name + ", hdr " + camera.allowHDR + ", path " + camera.actualRenderingPath);
        }
    }
}
