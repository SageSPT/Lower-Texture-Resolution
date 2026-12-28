using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LowerTextureResolution.Client;

internal static class MenuImages
{
    private const float QuietTime = 10f;

    private static readonly HashSet<string> MenuOnly = new HashSet<string>
    {
        "1 3440x1440",
        "2 3440x1440",
        "3 3440x1440",
        "4 3440x1440",
        "CharacterSelectionView_BackgroundType_Card 2580x1682",
        "TUE_Sprite_splash_screen_edition_icon_2k 5200x780",
        "Logo_USEC 1799x2048",
        "Prestige_Background_Hideout_Big 4280x1080",
        "CharacterSelectionView_CoolGuys 1695x1995",
        "Background 2560x1649",
        "RewardPopupHighlight 1734x1440",
        "BattlePass_Reward_Background 1734x1440",
        "CharacterSelectionView_BackgroundGlow 2622x872",
        "Top_glow_PVE 1920x1065",
        "Leagues_Info_Background 1184x1646",
        "LeftRight-Side_Glow 1636x1080",
        "SeasonReward_Background 1184x1354",
        "ProgressReward_BackgroundTexture 1520x974",
        "Frame_1440x810 1524x892",
        "Right_Man_New 826x1586",
        "map-2 1440x810",
        "map-3 1440x810",
        "map-1 1440x810",
        "Seasons_AllScreensGradient 1024x1024",
        "Left_Man_New 636x1579",
        "Logo_BEAR 1800x2048",
        "PlayerEqupmentWindow_Background 1191x859",
        "CharacterSelectionView_Fractions_Background 1704x1672",
        "Light_Green 1000x600",
        "Light_Red 1000x600",
        "BackgroundFull 2048x1152",
        "Window_Right 530x1030",
        "splash_10 1920x1080",
        "splash_7 1920x1080",
        "splash_4 1920x1080",
        "splash_9 1920x1080",
        "splash_16 1920x1080",
        "splash_11 1920x1080",
        "splash_17 1920x1080",
        "splash_2 1920x1080",
        "splash_8 1920x1080",
        "splash_18 1920x1080",
        "splash_20_Halloween_2026 1920x1080",
        "splash_14 1920x1080",
        "splash_6 1920x1080",
        "splash_1 1920x1080",
        "splash_5 1920x1080",
        "splash_12 1920x1080",
        "splash_19_season_1 1920x1080",
        "splash_3 1920x1080",
        "splash_13 1920x1080",
        "splash_15 1920x1080",
        "SeasonsIntroScreen_Background 1920x1080",
        "TUE_background 1920x1080",
        "3_Block_SeasonCharacter 1050x621",
        "3_Block_EXP 1050x621",
        "1_Block_CORDBreach 1050x621",
        "4_Block_LeagueRanks 1050x621",
        "1_Block_SE1_Leaguess 1050x621",
        "5_Block_LeagueRewards 1050x621",
        "2_Block_Seasons 1050x621",
        "5_Block_BattlePass1 1050x621",
        "2_Block_Leaderboard 1050x621",
        "4_Block_Modificators 1050x621",
        "pvp_seasonal_glow_idle 1992x1016",
        "pvp_seasonal_glow_hover 1992x1016",
        "Window_Central 800x590",
        "Sesons_PerkTemplate_Background-Gradient 1560x272",
        "Sesons_PerkTemplate_Background-GradientWhite 1560x272",
        "Sesons_PerkTemplate_Background-Shadow 1560x272",
        "EfT_Logo_Credits 960x446",
        "BattlePass_RewardPageList_Background 880x1768",
        "TUE_Sprite_splash_screen_edition_icon 3200x480",
    };

    private static readonly List<Image> Users = new List<Image>();
    private static float? _freeAt;

    public static void Update()
    {
        if (_freeAt == null)
        {
            _freeAt = Time.unscaledTime + QuietTime;
        }
        if (Time.unscaledTime >= _freeAt.Value)
        {
            _freeAt = float.MaxValue;
            Free();
        }
    }

    public static void Stop()
    {
        if (_freeAt == null)
        {
            return;
        }
        _freeAt = null;

        foreach (Image image in Users)
        {
            if (image != null)
            {
                image.SetAllDirty();
            }
        }
        Users.Clear();
    }

    private static void Free()
    {
        Dictionary<string, Texture2D> images = new Dictionary<string, Texture2D>();
        foreach (Texture2D texture in Resources.FindObjectsOfTypeAll<Texture2D>())
        {
            string key = Key(texture);
            if (MenuOnly.Contains(key) && !texture.isReadable)
            {
                images[key] = texture;
            }
        }
        if (images.Count == 0)
        {
            return;
        }

        foreach (RawImage image in Resources.FindObjectsOfTypeAll<RawImage>())
        {
            Texture texture = image.texture;
            if (texture != null)
            {
                images.Remove(Key(texture));
            }
        }

        List<(Image Image, string Key)> found = new List<(Image, string)>();
        HashSet<string> visible = new HashSet<string>();
        foreach (Image image in Resources.FindObjectsOfTypeAll<Image>())
        {
            Sprite sprite = image.overrideSprite;
            Texture2D texture = sprite == null ? null : sprite.texture;
            string key = texture == null ? null : Key(texture);
            if (key == null || !images.ContainsKey(key))
            {
                continue;
            }
            found.Add((image, key));
            if (CanBeVisible(image))
            {
                visible.Add(key);
            }
        }

        long pixels = 0;
        int count = 0;
        foreach (KeyValuePair<string, Texture2D> image in images)
        {
            if (!visible.Contains(image.Key))
            {
                pixels += (long)image.Value.width * image.Value.height;
                count++;
                Resources.UnloadAsset(image.Value);
            }
        }
        foreach ((Image image, string key) in found)
        {
            if (!visible.Contains(key))
            {
                Users.Add(image);
            }
        }
        Plugin.LogDebug("freed " + count + " menu images, " + (pixels / 1000000f).ToString("0.0") + " million pixels, kept " + visible.Count + " that can be visible");
    }

    private static bool CanBeVisible(Image image)
    {
        if (!image.isActiveAndEnabled)
        {
            return false;
        }
        Canvas canvas = image.canvas;
        return canvas != null && canvas.isActiveAndEnabled;
    }

    private static string Key(Texture texture)
    {
        return texture.name + " " + texture.width + "x" + texture.height;
    }
}
