using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests;

public class SettingsContextExtensionsTests
{
    #region Variables

    private readonly ISettingsContext _context;

    #endregion

    #region Constructors

    public SettingsContextExtensionsTests()
    {
        _context = GameSettings.CreateSettingsContext<TestGameSettings>();
    }

    #endregion

    #region GetEffectiveSettings

    [Fact]
    public void GetEffectiveSettings_SameSettingsType_ReturnsTypedSettings()
    {
        // Arrange

        // Act
        var settings = _context.GetEffectiveSettings<TestGameSettings>();

        // Assert
        Assert.Equal(500, settings.StartingGold);
    }

    [Fact]
    public void GetEffectiveSettings_DifferentSettingsType_ThrowsInvalidCastException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidCastException>(() => _context.GetEffectiveSettings<TestAudioSettings>());
    }

    #endregion
}
