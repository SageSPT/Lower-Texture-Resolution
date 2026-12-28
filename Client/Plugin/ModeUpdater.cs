using System;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace LowerTextureResolution.Client;

public class ModeUpdater : MonoBehaviour
{
    public ModeUpdater(IntPtr pointer) : base(pointer)
    {
    }

    public void Update()
    {
        RaidState.Update();
        TextureLimit.Update(Settings.Enabled.Value && RaidState.Active);
    }

    public void LateUpdate()
    {
        GameWorld world = null;
        if (Settings.Enabled.Value && RaidState.Active && Singleton<GameWorld>.Instantiated)
        {
            world = Singleton<GameWorld>.Instance;
        }

        if (world != null && world.MainPlayer != null)
        {
            Painter.Draw(world);
            IdleBuffers.Update();
            UpdateOptional();
        }
        else
        {
            Painter.Stop();
            IdleBuffers.Reset();
            MenuImages.Stop();
            SmallerMaps.Stop();
        }

        if (Settings.DebugInfo.Value)
        {
            MemoryReport.Update();
        }
    }

    private static void UpdateOptional()
    {
        if (Settings.FreeMenuImages.Value)
        {
            MenuImages.Update();
        }
        else
        {
            MenuImages.Stop();
        }

        if (Settings.SmallerMaps.Value)
        {
            SmallerMaps.Update();
        }
        else
        {
            SmallerMaps.Stop();
        }
    }
}
