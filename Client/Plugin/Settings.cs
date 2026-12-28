using BepInEx.Configuration;

namespace LowerTextureResolution.Client;

internal static class Settings
{
    public static ConfigEntry<bool> Enabled;
    public static ConfigEntry<bool> ShatterEnemies;
    public static ConfigEntry<bool> Dismember;
    public static ConfigEntry<float> Brightness;
    public static ConfigEntry<bool> FreeMenuImages;
    public static ConfigEntry<bool> SmallerMaps;
    public static ConfigEntry<bool> DebugInfo;

    public static void Bind(ConfigFile config)
    {
        Enabled = config.Bind("General", "Enabled", false,
            "The same as Lower under Texture quality in the graphics settings. Works right away, also in a raid.");
        ShatterEnemies = config.Bind("General", "Shatter enemies", true,
            "Enemies burst into red shards when they die. The body stays and can still be looted.");
        Dismember = config.Bind("General", "Dismember", true,
            "A killing shot to the head, an arm or a leg shatters only that part, and it is gone from the body. Other kills use Shatter enemies.");
        Brightness = config.Bind("General", "World brightness", 0.5f,
            new ConfigDescription("How bright the white world is by itself. 0 uses only the light of the map.", new AcceptableValueRange<float>(0f, 1f)));
        FreeMenuImages = config.Bind("Memory", "Free menu images", true,
            "Takes big menu pictures out of graphics memory during a raid. The game loads them again when a menu shows them.");
        SmallerMaps = config.Bind("Memory", "Smaller shadow and rain maps", true,
            "Halves the size of the maps for distant shadows and for places the rain does not reach. Far shadows get a little less sharp.");
        DebugInfo = config.Bind("Debug", "Debug info", false,
            "Writes to the BepInEx log what the mode does and what uses graphics memory. The game freezes for a moment when the list is made. Errors are always written.");
    }
}
