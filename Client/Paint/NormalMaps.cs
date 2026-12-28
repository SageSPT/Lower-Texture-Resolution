using System;
using System.Collections.Generic;
using UnityEngine;

namespace LowerTextureResolution.Client;

internal static class NormalMaps
{
    private const float SmallestMip = 12f;

    private static readonly int[] Properties =
    {
        Shader.PropertyToID("_BumpMap"),
        Shader.PropertyToID("_BumpMap0"),
        Shader.PropertyToID("_BumpMap1"),
        Shader.PropertyToID("_BumpMap2"),
        Shader.PropertyToID("_DetailNormalMap"),
        Shader.PropertyToID("_NormalMap1"),
        Shader.PropertyToID("_NormalMap2"),
        Shader.PropertyToID("_NormalSAO")
    };

    private static readonly Dictionary<IntPtr, (Texture Texture, float Bias)> Changed = new Dictionary<IntPtr, (Texture, float)>();

    public static void Flatten()
    {
        foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
        {
            foreach (int property in Properties)
            {
                if (!material.HasTexture(property))
                {
                    continue;
                }
                Texture texture = material.GetTexture(property);
                if (texture == null || Changed.ContainsKey(texture.Pointer))
                {
                    continue;
                }
                Changed.Add(texture.Pointer, (texture, texture.mipMapBias));
                texture.mipMapBias = SmallestMip;
            }
        }
        Plugin.LogDebug("flattened " + Changed.Count + " normal maps");
    }

    public static void Restore()
    {
        foreach ((Texture texture, float bias) in Changed.Values)
        {
            if (texture != null)
            {
                texture.mipMapBias = bias;
            }
        }
        Changed.Clear();
    }
}
