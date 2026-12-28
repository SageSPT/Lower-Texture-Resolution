using System.Diagnostics;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace LowerTextureResolution.Client;

[BepInPlugin("com.sage.lowertextureresolution", "Lower Texture Resolution", Version)]
[BepInDependency("com.sptushonka.core", "~5.0.0")]
public class Plugin : BasePlugin
{
    public const string Version = "1.0.0";

    private const int SupportedGameBuild = 48982;

    internal static new ManualLogSource Log;

    public override void Load()
    {
        Log = base.Log;

        int gameBuild = FileVersionInfo.GetVersionInfo(BepInEx.Paths.ExecutablePath).FilePrivatePart;
        if (gameBuild != SupportedGameBuild)
        {
            Log.LogError("not active: made for game build " + SupportedGameBuild + ", this is " + gameBuild);
            return;
        }

        if (!PaintAssets.Load(Path.GetDirectoryName(typeof(Plugin).Assembly.Location)))
        {
            return;
        }

        Settings.Bind(Config);

        new RaidLoadPatch().Enable();
        new RaidLeavePatch().Enable();
        new TextureQualityPatch().Enable();
        new PlayerDeathPatch().Enable();
        new PreviewSizePatch().Enable();
        new GraphicsTabPatch().Enable();
        new SettingsComparePatch().Enable();
        new SettingsSavePatch().Enable();
        new SettingsRevertPatch().Enable();
        new SettingsClosePatch().Enable();

        AddComponent<ModeUpdater>();
        Log.LogInfo("Lower Texture Resolution " + Version + " loaded");
    }

    internal static void LogDebug(string message)
    {
        if (Settings.DebugInfo.Value)
        {
            Log.LogInfo(message);
        }
    }
}
