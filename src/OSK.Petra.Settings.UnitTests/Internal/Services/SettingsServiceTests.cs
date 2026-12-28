using Moq;
using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class SettingsServiceTests
{
    #region Variables

    private readonly Mock<ISettingsRepository<TestGameSettings>> _mockRepository;
    private readonly SettingsService _service;

    #endregion

    #region Constructors

    public SettingsServiceTests()
    {
        _mockRepository = new Mock<ISettingsRepository<TestGameSettings>>();

        var mockServiceProvider = new Mock<IServiceProvider>();
        mockServiceProvider.Setup(provider => provider.GetService(typeof(ISettingsRepository<TestGameSettings>)))
            .Returns(_mockRepository.Object);
        mockServiceProvider.Setup(provider => provider.GetService(typeof(ISettingComponentProvider)))
            .Returns(Mock.Of<ISettingComponentProvider>());

        _service = new SettingsService([], mockServiceProvider.Object);
    }

    #endregion

    #region OpenWorkspaceAsync

    [Fact]
    public async Task OpenWorkspaceAsync_RepositoryHasSavedSettings_ReturnsWorkspaceWithSavedValues()
    {
        // Arrange
        var savedSettings = new TestGameSettings { StartingGold = 750, FrameLimit = 60, Audio = new() { MasterVolume = 0.25f } };
        _mockRepository.Setup(repository => repository.ApplySettingsAsync(It.IsAny<ISettingsContext>(), It.IsAny<CancellationToken>()))
            .Callback((ISettingsContext context, CancellationToken _) => context.ApplySettings(savedSettings))
            .ReturnsAsync(Out.Success());

        // Act
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.True(output.IsSuccessful);
        var settings = output.Data.GetCurrentSettings();
        Assert.Equal(750, settings.StartingGold);
        Assert.Equal(60, settings.FrameLimit);
        Assert.Equal(0.25f, settings.Audio.MasterVolume);
    }

    [Fact]
    public async Task OpenWorkspaceAsync_RepositoryFails_ReturnsRepositoryError()
    {
        // Arrange
        _mockRepository.Setup(repository => repository.ApplySettingsAsync(It.IsAny<ISettingsContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Out.DataNotFound());

        // Act
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(OutputStatus.DataNotFound, output.StatusCode.Status);
    }

    #endregion

    #region CreateSettingsContext

    [Fact]
    public void CreateSettingsContext_NestedGroupChangedInAnotherContext_KeepsOwnValues()
    {
        // Arrange
        var changedContext = _service.CreateSettingsContext<TestGameSettings>();
        changedContext.ApplySettings(new TestGameSettings { Audio = new() { MasterVolume = 1 } });

        // Act
        var context = _service.CreateSettingsContext<TestGameSettings>();

        // Assert
        Assert.Equal(1, changedContext.GetSettings().Audio.MasterVolume);
        Assert.Equal(0.5f, context.GetSettings().Audio.MasterVolume);
    }

    [Fact]
    public void CreateSettingsContext_SingleChoiceOnNumericProperty_BuildsSettingWithChoices()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestGameSettings>();

        // Assert
        var setting = Assert.Single(context.Settings.Select(handle => handle.Setting).OfType<SingleChoiceSetting<int>>());
        Assert.Equal([30, 60], setting.Choices.Select(choice => choice.Value));
        Assert.Equal(30, setting.DefaultValue);
    }

    [Fact]
    public void CreateSettingsContext_DecimalProperty_BuildsNumericSetting()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestGameSettings>();

        // Assert
        Assert.Single(context.Settings, handle => handle.Setting is NumericSetting<decimal>);
    }

    [Fact]
    public void CreateSettingsContext_ReadOnlyProperty_IsNotASetting()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestGameSettings>();

        // Assert
        Assert.DoesNotContain(context.Settings, handle => handle.Setting is BooleanSetting);
        Assert.Equal(500, context.GetSettings().StartingGold);
    }

    [Fact]
    public void CreateSettingsContext_UnsupportedPropertyType_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _service.CreateSettingsContext<TestUnsupportedSettings>());
    }

    #endregion
}