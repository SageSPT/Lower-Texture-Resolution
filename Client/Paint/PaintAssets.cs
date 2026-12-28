using System.IO;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace LowerTextureResolution.Client;

internal static class PaintAssets
{
    private const string BundleName = "lowertextureresolution";

    public static Material Paint { get; private set; }

    public static GameObject Shards { get; private set; }

    public static GameObject PartShards { get; private set; }

    public static bool Load(string folder)
    {
        string path = Path.Combine(folder, BundleName);
        AssetBundle bundle = File.Exists(path) ? AssetBundle.LoadFromFile(path) : null;
        if (bundle == null)
        {
            Plugin.Log.LogError("not active: could not load " + path);
            return false;
        }

        Paint = bundle.LoadAsset<Material>("Paint").KeepLoaded();
        Shards = bundle.LoadAsset<GameObject>("Shards").KeepLoaded();
        PartShards = bundle.LoadAsset<GameObject>("PartShards").KeepLoaded();
        bundle.Unload(false);

        if (Paint == null || Shards == null || PartShards == null || !Paint.shader.isSupported)
        {
            Plugin.Log.LogError("not active: this graphics card can't use the shader");
            return false;
        }
        return true;
    }
}
