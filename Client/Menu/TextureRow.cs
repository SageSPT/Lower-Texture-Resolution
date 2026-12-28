using System;
using EFT;
using EFT.UI;
using EFT.UI.Settings;
using GameStrings = Il2CppSystem.Collections.Generic.List<string>;
using GameStringSequence = Il2CppSystem.Collections.Generic.IEnumerable<string>;

namespace LowerTextureResolution.Client;

internal static class TextureRow
{
    private const string LowerName = "lower";
    private const string Description =
        "Lower uses the smallest textures in raids and paints the world in plain white, so the graphics card needs less memory. " +
        "Weapons are black and enemies are red.";

    private static readonly string[] LevelKeys =
    [
        "Settings/Graphics/Low",
        "Settings/Graphics/Medium",
        "Settings/Graphics/High",
        "Settings/Graphics/Ultra"
    ];

    private static SettingsScreen _screen;
    private static DropDownBox _gameBox;
    private static DropDownBox _box;
    private static string[] _names;
    private static int _level;
    private static bool? _edit;

    public static bool HasEdit
    {
        get { return _edit.HasValue; }
    }

    private static bool Lower
    {
        get { return _edit ?? Settings.Enabled.Value; }
    }

    public static void Add(GraphicsSettingsTab tab)
    {
        SettingDropDown gameRow = FindGameRow(tab);
        if (gameRow == null)
        {
            Plugin.Log.LogError("texture quality row not found, Lower is only in the settings file");
            return;
        }

        SettingDropDown row = tab.CreateControl(tab._dropDownTemplate, tab._settingsContainer);
        row.gameObject.name = "LowerTextureResolution";
        row.transform.SetSiblingIndex(tab._currentControlIndex++);
        row.gameObject.SetActive(true);
        row.SetText(gameRow.Text.LocalizationKey);

        SettingsTooltipData tooltip = SettingsTooltipData.CustomText(ESettingsOption.None, Description);
        tooltip.Title = gameRow.Text.LocalizationKey.Localized().TrimEnd(':');
        row.SetTooltip(tooltip, tab._tooltip);

        _screen = tab.GetComponentInParent<SettingsScreen>(true);
        _gameBox = gameRow.DropDown;
        _box = row.DropDown;
        _level = tab._tempSettings.TextureQuality.Value;
        _names = LevelNames();

        bool inRaid = tab._isInRaidBlockersActive;
        int raidLevel = _level;
        _box.Show(ToGameList(_names), new Func<int, bool>(index => !inRaid || index == 0 || index == raidLevel + 1));
        _box._onValueChanged.Subscribe(new Action<int>(Picked));
        row.UI.AddDisposable(tab._tempSettings.TextureQuality.Subscribe(new Action<int>(LevelChanged)));
        row.UI.AddDisposable((Il2CppSystem.Action)new Action(_box.Close));

        Refresh();
        gameRow.gameObject.SetActive(false);
    }

    public static void Save()
    {
        if (_edit.HasValue)
        {
            Settings.Enabled.Value = _edit.Value;
            _edit = null;
        }
    }

    public static void Revert()
    {
        _edit = null;
        Refresh();
    }

    public static void Close()
    {
        _edit = null;
        _screen = null;
        _gameBox = null;
        _box = null;
    }

    private static SettingDropDown FindGameRow(GraphicsSettingsTab tab)
    {
        int count = tab._createdControls.Count;
        return count == 0 ? null : tab._createdControls[count - 1].TryCast<SettingDropDown>();
    }

    private static string[] LevelNames()
    {
        string[] names = new string[LevelKeys.Length + 1];
        names[0] = LowerName;
        for (int i = 0; i < LevelKeys.Length; i++)
        {
            names[i + 1] = LevelKeys[i].Localized();
        }
        return names;
    }

    private static GameStringSequence ToGameList(string[] names)
    {
        GameStrings list = new GameStrings();
        foreach (string name in names)
        {
            list.Add(name);
        }
        return list.Cast<GameStringSequence>();
    }

    private static void Picked(int index)
    {
        bool lower = index == 0;
        _edit = lower == Settings.Enabled.Value ? null : lower;

        int level = index - 1;
        if (!lower && level != _level && _gameBox != null)
        {
            _gameBox._onValueChanged._onChangeField?.Invoke(level);
        }
        if (_edit.HasValue && _screen != null)
        {
            _screen.SetSaveButtonActive(true);
        }
    }

    private static void LevelChanged(int level)
    {
        _level = level;
        Refresh();
    }

    private static void Refresh()
    {
        if (_box != null)
        {
            int index = Lower ? 0 : _level + 1;
            _box.CurrentIndex = index;
            _box.SetTextInternal(_names[index]);
        }
    }
}
