using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class SettingsContextTests
{
    #region Variables

    private readonly SettingsContext<TestGameSettings> _context;

    #endregion

    #region Constructors

    public SettingsContextTests()
    {
        _context = new SettingsService([], null!).CreateSettingsContext<TestGameSettings>();
    }

    #endregion

    #region TrySetSettingHandleProperties

    [Fact]
    public void TrySetSettingHandleProperties_MultiWordProperty_OverridesHandleName()
    {
        // Arrange

        // Act
        var result = _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.StartingGold, overrides => overrides.Name = "Gold");

        // Assert
        Assert.True(result);
        Assert.Contains(_context.Settings, handle => handle.SettingName == "Gold" && handle.Setting.Name == "Starting Gold");
    }

    [Fact]
    public void TrySetSettingHandleProperties_NestedProperty_OverridesNestedHandleName()
    {
        // Arrange

        // Act
        var result = _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.Audio.MasterVolume, overrides => overrides.Name = "Volume");

        // Assert
        Assert.True(result);
        var handle = Assert.Single(Assert.Single(_context.SubGroups).Settings);
        Assert.Equal("Volume", handle.SettingName);
    }

    [Fact]
    public void TrySetSettingHandleProperties_PropertyIsNotASetting_ReturnsFalse()
    {
        // Arrange

        // Act
        var result = _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.HasPlayerName, overrides => overrides.Name = "Named");

        // Assert
        Assert.False(result);
    }

    #endregion

    #region ApplyDefaults

    [Fact]
    public void ApplyDefaults_ValuesChanged_RestoresAllDefaults()
    {
        // Arrange
        _context.ApplySettings(new TestGameSettings { StartingGold = 10, FrameLimit = 60, PlayerName = "Bob", Audio = new() { MasterVolume = 1 } });

        // Act
        _context.ApplyDefaults();

        // Assert
        var settings = _context.GetSettings();
        Assert.Equal(500, settings.StartingGold);
        Assert.Equal(30, settings.FrameLimit);
        Assert.Null(settings.PlayerName);
        Assert.Equal(0.5f, settings.Audio.MasterVolume);
    }

    #endregion
}