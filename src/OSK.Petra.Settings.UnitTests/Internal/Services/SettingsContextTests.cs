using OSK.Petra.Settings.Internal;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;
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
        _context = new SettingsService([], EmptyServiceProvider.Instance).CreateSettingsContext<TestGameSettings>();
    }

    #endregion

    #region TrySetSettingHandleProperties

    [Fact]
    public void TrySetSettingHandleProperties_NullExpression_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _context.TrySetSettingHandleProperties<TestGameSettings>(null!, _ => { }));
    }

    [Fact]
    public void TrySetSettingHandleProperties_NullConfigurator_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.StartingGold, null!));
    }

    [Fact]
    public void TrySetSettingHandleProperties_MultiWordProperty_OverridesHandle()
    {
        // Arrange

        // Act
        var result = _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.StartingGold, overrides =>
        {
            overrides.Name = "Gold";
            overrides.Description = "Gold at the start";
            overrides.Category = "Economy";
        });

        // Assert
        Assert.True(result);
        var handle = GetHandle(nameof(TestGameSettings.StartingGold));
        Assert.Equal("Gold", handle.SettingName);
        Assert.Equal("Gold at the start", handle.SettingDescription);
        Assert.Equal("Economy", handle.SettingCategory);
        Assert.Equal("Starting Gold", handle.Setting.Name);
    }

    [Fact]
    public void TrySetSettingHandleProperties_EmptyOverrides_RestoresSettingName()
    {
        // Arrange
        _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.StartingGold, overrides => overrides.Name = "Gold");

        // Act
        var result = _context.TrySetSettingHandleProperties<TestGameSettings>(settings => settings.StartingGold, _ => { });

        // Assert
        Assert.True(result);
        Assert.Equal("Starting Gold", GetHandle(nameof(TestGameSettings.StartingGold)).SettingName);
    }

    [Fact]
    public void TrySetSettingHandleProperties_NestedProperty_OverridesNestedHandle()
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

    [Fact]
    public void TrySetSettingHandleProperties_GroupIsNotInContext_ReturnsFalse()
    {
        // Arrange

        // Act
        var result = _context.TrySetSettingHandleProperties<TestGroupedSettings>(settings => settings.NamedByClass.IsMuted, overrides => overrides.Name = "Muted");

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

    #region ApplySettings

    [Fact]
    public void ApplySettings_ValidSettings_ChangesAllValues()
    {
        // Arrange
        var newSettings = new TestGameSettings { StartingGold = 10, FrameLimit = 60, PlayerName = "Bob", PriceModifier = 1.5m, Audio = new() { MasterVolume = 1 } };

        // Act
        var output = _context.ApplySettings(newSettings);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Equivalent(newSettings, _context.GetSettings(), strict: true);
    }

    [Fact]
    public void ApplySettings_SomeInvalidValues_ReturnsAllErrorsAndAppliesTheRest()
    {
        // Arrange
        var newSettings = new TestGameSettings { StartingGold = -1, FrameLimit = 60, Audio = new() { MasterVolume = 2 } };

        // Act
        var output = _context.ApplySettings(newSettings);

        // Assert
        Assert.False(output.IsSuccessful);
        Assert.Equal(2, output.ErrorInformation.Messages.Count);
        var settings = _context.GetSettings();
        Assert.Equal(500, settings.StartingGold);
        Assert.Equal(60, settings.FrameLimit);
        Assert.Equal(0.5f, settings.Audio.MasterVolume);
    }

    [Fact]
    public void ApplySettings_NullGroup_KeepsGroupValues()
    {
        // Arrange
        var newSettings = new TestGameSettings { StartingGold = 10, FrameLimit = 60, Audio = null! };

        // Act
        var output = _context.ApplySettings(newSettings);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Equal(0.5f, _context.GetSettings().Audio.MasterVolume);
    }

    [Fact]
    public void ApplySettings_NullSettings_ReturnsError()
    {
        // Arrange

        // Act
        var output = _context.ApplySettings(null);

        // Assert
        Assert.False(output.IsSuccessful);
    }

    [Fact]
    public void ApplySettings_DifferentSettingsType_ReturnsError()
    {
        // Arrange

        // Act
        var output = _context.ApplySettings(new TestAudioSettings());

        // Assert
        Assert.False(output.IsSuccessful);
    }

    #endregion

    #region GetSettings

    [Fact]
    public void GetSettings_ReturnedSettingsChanged_DoesNotChangeContext()
    {
        // Arrange
        _context.GetSettings().StartingGold = 10;

        // Act
        var settings = _context.GetSettings();

        // Assert
        Assert.Equal(500, settings.StartingGold);
    }

    #endregion

    #region Helpers

    private ISettingHandle GetHandle(string propertyName)
        => _context.Settings.Single(handle => handle.Property.Name == propertyName);

    #endregion
}
