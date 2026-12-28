using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Comfort.Common;
using EFT;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace LowerTextureResolution.Client;

internal static class MemoryReport
{
    private const float Delay = 45f;
    private const int Longest = 40;

    private static bool _wasInRaid;
    private static bool _wasOn;
    private static float _next = float.MaxValue;

    public static void Update()
    {
        bool inRaid = Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.MainPlayer != null;
        bool on = Settings.Enabled.Value;
        if (inRaid != _wasInRaid || on != _wasOn)
        {
            _wasInRaid = inRaid;
            _wasOn = on;
            _next = Time.unscaledTime + Delay;
        }

        if (Time.unscaledTime >= _next)
        {
            _next = float.MaxValue;
            Write(inRaid, on);
        }
    }

    private static void Write(bool inRaid, bool on)
    {
        List<(string Kind, string Name, long Bytes)> items = new List<(string, string, long)>();
        foreach (Texture texture in Resources.FindObjectsOfTypeAll<Texture>())
        {
            items.Add(Measure(texture));
        }
        foreach (Mesh mesh in Resources.FindObjectsOfTypeAll<Mesh>())
        {
            items.Add(("Mesh", mesh.name + (mesh.isReadable ? " readable" : ""), MeshBytes(mesh)));
        }

        StringBuilder text = new StringBuilder();
        text.AppendLine("memory, in raid " + inRaid + ", mode on " + on + ", texture limit " + QualitySettings.globalTextureMipmapLimit);
        foreach (IGrouping<string, (string Kind, string Name, long Bytes)> group in items.GroupBy(item => item.Kind).OrderByDescending(group => group.Sum(item => item.Bytes)))
        {
            text.AppendLine(Megabytes(group.Sum(item => item.Bytes)) + " MB in " + group.Count() + " " + group.Key);
        }
        text.AppendLine("screen buffers:");
        foreach (var group in items.Where(item => item.Kind == "RenderTexture" && item.Bytes > 0).GroupBy(item => item.Name).OrderByDescending(group => group.Sum(item => item.Bytes)).Take(Longest))
        {
            text.AppendLine(Megabytes(group.Sum(item => item.Bytes)) + " MB in " + group.Count() + " " + group.Key);
        }
        text.AppendLine("images without smaller sizes:");
        foreach (var item in items.Where(item => item.Kind == "Texture2D without smaller sizes").OrderByDescending(item => item.Bytes).Take(Longest * 3))
        {
            text.AppendLine(Megabytes(item.Bytes) + " MB " + item.Name);
        }
        text.AppendLine("largest:");
        foreach ((string kind, string name, long bytes) in items.OrderByDescending(item => item.Bytes).Take(Longest))
        {
            text.AppendLine(Megabytes(bytes) + " MB " + kind + " " + name);
        }
        Plugin.LogDebug(text.ToString());
    }

    private static (string, string, long) Measure(Texture texture)
    {
        RenderTexture target = texture.TryCast<RenderTexture>();
        if (target != null)
        {
            long bytes = 0;
            if (target.IsCreated())
            {
                int layers = target.volumeDepth * (target.dimension == UnityEngine.Rendering.TextureDimension.Cube ? 6 : 1);
                bytes = (Chain(target, target.graphicsFormat, 0, target.useMipMap ? target.mipmapCount : 1)
                    + Chain(target, target.depthStencilFormat, 0, 1)) * layers * Math.Max(1, target.antiAliasing);
            }
            return ("RenderTexture", Describe(texture) + " depth " + target.depthStencilFormat, bytes);
        }

        Texture2D flat = texture.TryCast<Texture2D>();
        if (flat != null)
        {
            string kind = flat.mipmapCount == 1 ? "Texture2D without smaller sizes" : flat.ignoreMipmapLimit ? "Texture2D that ignores the limit" : "Texture2D";
            return (kind, Describe(texture), Chain(texture, texture.graphicsFormat, flat.activeMipmapLimit, texture.mipmapCount));
        }

        Texture2DArray array = texture.TryCast<Texture2DArray>();
        if (array != null)
        {
            return (array.ignoreMipmapLimit ? "Texture2DArray that ignores the limit" : "Texture2DArray", Describe(texture) + " x" + array.depth,
                Chain(texture, texture.graphicsFormat, array.activeMipmapLimit, texture.mipmapCount) * array.depth);
        }

        int slices = 1;
        Texture3D volume = texture.TryCast<Texture3D>();
        CubemapArray cubes = texture.TryCast<CubemapArray>();
        if (volume != null)
        {
            slices = volume.depth;
        }
        else if (cubes != null)
        {
            slices = cubes.cubemapCount * 6;
        }
        else if (texture.dimension == UnityEngine.Rendering.TextureDimension.Cube)
        {
            slices = 6;
        }
        return (texture.dimension.ToString(), Describe(texture) + " x" + slices, Chain(texture, texture.graphicsFormat, 0, texture.mipmapCount) * slices);
    }

    private static long Chain(Texture texture, GraphicsFormat format, int first, int mips)
    {
        if (format == GraphicsFormat.None)
        {
            return 0;
        }
        long blockSize = GraphicsFormatUtility.GetBlockSize(format);
        int blockWidth = (int)GraphicsFormatUtility.GetBlockWidth(format);
        int blockHeight = (int)GraphicsFormatUtility.GetBlockHeight(format);
        long bytes = 0;
        for (int mip = Math.Min(first, mips - 1); mip < mips; mip++)
        {
            long columns = (Math.Max(1, texture.width >> mip) + blockWidth - 1) / blockWidth;
            long rows = (Math.Max(1, texture.height >> mip) + blockHeight - 1) / blockHeight;
            bytes += columns * rows * blockSize;
        }
        return bytes;
    }

    private static long MeshBytes(Mesh mesh)
    {
        long bytes = 0;
        for (int stream = 0; stream < mesh.vertexBufferCount; stream++)
        {
            bytes += (long)mesh.GetVertexBufferStride(stream) * mesh.vertexCount;
        }
        long indices = 0;
        for (int part = 0; part < mesh.subMeshCount; part++)
        {
            indices += mesh.GetIndexCount(part);
        }
        return bytes + indices * (mesh.indexFormat == UnityEngine.Rendering.IndexFormat.UInt32 ? 4 : 2);
    }

    private static string Describe(Texture texture)
    {
        return texture.name + " " + texture.width + "x" + texture.height + " " + texture.graphicsFormat;
    }

    private static string Megabytes(long bytes)
    {
        return (bytes / 1048576f).ToString("0.0");
    }
}
