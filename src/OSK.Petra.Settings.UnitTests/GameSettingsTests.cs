using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests;

public class GameSettingsTests
{
    #region CreateSettingsContext

    [Fact]
    public void CreateSettingsContext_NoSettings_UsesDefaults()
    {
        // Arrange

        // Act
        var context = GameSettings.CreateSettingsContext<TestGameSettings>();

        // Assert
        Assert.Equal(500, context.GetSettings().StartingGold);
    }

    [Fact]
    public void CreateSettingsContext_ValidSettings_UsesTheirValues()
    {
        // Arrange
        var settings = new TestGameSettings { StartingGold = 20, FrameLimit = 60 };

        // Act
        var context = GameSettings.CreateSettingsContext(settings);

        // Assert
        Assert.Equal(20, context.GetSettings().StartingGold);
        Assert.Equal(60, context.GetSettings().FrameLimit);
    }

    [Fact]
    public void CreateSettingsContext_ChoiceProviderWithoutDependencies_UsesItsChoices()
    {
        // Arrange

        // Act
        var context = GameSettings.CreateSettingsContext<TestLanguageSettings>();

        // Assert
        Assert.Equal("fr", context.GetSettings().Language);
        Assert.False(context.ApplySettings(new TestLanguageSettings { Language = "de" }).IsSuccessful);
    }

    [Fact]
    public void CreateSettingsContext_InvalidSettings_ThrowsArgumentException()
    {
        // Arrange
        var settings = new TestGameSettings { StartingGold = -1, FrameLimit = 60 };

        // Act/Assert
        Assert.Throws<ArgumentException>(() => GameSettings.CreateSettingsContext(settings));
    }

    #endregion
}
