using Moq;
using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Internal;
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

        mockServiceProvider.Setup(provider => provider.GetService(typeof(IServiceProvider)))
            .Returns(mockServiceProvider.Object);

        _service = new SettingsService([], mockServiceProvider.Object);
    }

    #endregion

    #region OpenWorkspaceAsync

    [Fact]
    public async Task OpenWorkspaceAsync_RepositoryHasSavedSettings_ReturnsWorkspaceWithSavedValues()
    {
        // Arrange
        var savedSettings = new TestGameSettings { StartingGold = 750, FrameLimit = 60, Audio = new() { MasterVolume = 0.25f } };
        SetupLoad(Out.Success(savedSettings));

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
        SetupLoad(Out.InvalidRequest<TestGameSettings>("The file is corrupt."));

        // Act
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(OutputStatus.InvalidRequest, output.StatusCode.Status);
    }

    [Fact]
    public async Task OpenWorkspaceAsync_NothingSaved_ReturnsWorkspaceWithDefaults()
    {
        // Arrange
        SetupLoad(Out.DataNotFound<TestGameSettings>());

        // Act
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Empty(output.Data.LoadErrors);
        Assert.Equal(500, output.Data.GetCurrentSettings().StartingGold);
    }

    [Fact]
    public async Task OpenWorkspaceAsync_InvalidSavedValue_UsesDefaultAndReportsError()
    {
        // Arrange
        SetupLoad(Out.Success(new TestGameSettings { StartingGold = -1, FrameLimit = 60 }));

        // Act
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Single(output.Data.LoadErrors);
        Assert.Equal(500, output.Data.GetCurrentSettings().StartingGold);
        Assert.Equal(60, output.Data.GetCurrentSettings().FrameLimit);
    }

    #endregion

    #region CreateSettingsContext

    [Fact]
    public void CreateSettingsContext_InitializedProperties_UsesInitialValuesAsDefaults()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestInitializedSettings>();

        // Assert
        var settings = context.GetSettings();
        Assert.True(settings.VSync);
        Assert.Equal(TestQuality.High, settings.Quality);
        Assert.True(settings.Audio.IsMuted);
    }

    [Fact]
    public void CreateSettingsContext_AttributeDefaultOnInitializedProperty_UsesAttributeDefault()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestInitializedSettings>();

        // Assert
        Assert.Equal(5, context.GetSettings().Lives);
    }

    [Fact]
    public void CreateSettingsContext_InitialValueIsNotAChoice_UsesFirstChoice()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestInitializedSettings>();

        // Assert
        Assert.Equal(1, context.GetSettings().Unmatched);
    }

    [Fact]
    public void CreateSettingsContext_Groups_NamedByPropertyThenClassThenPropertyName()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestGroupedSettings>();

        // Assert
        Assert.Equal(["Property Name", "Class Name", "Unnamed Group"], context.SubGroups.Select(group => group.Name));
    }

    [Fact]
    public void CreateSettingsContext_InheritedProperties_AreIncluded()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestDerivedSettings>();

        // Assert
        Assert.Equal([nameof(TestDerivedSettings.IsSurround), nameof(TestDerivedSettings.MasterVolume)], context.Settings.Select(handle => handle.Property.Name));
    }

    [Fact]
    public void CreateSettingsContext_CustomFactory_BuildsCustomSetting()
    {
        // Arrange
        var descriptor = new SettingFactoryDescriptor(typeof(TestCharSettingFactory), (type, _) => type == typeof(char));
        var service = new SettingsService([descriptor], EmptyServiceProvider.Instance);

        // Act
        var context = service.CreateSettingsContext<TestUnsupportedSettings>();

        // Assert
        Assert.IsType<TestCharSetting>(Assert.Single(context.Settings).Setting);
    }

    [Fact]
    public void CreateSettingsContext_SingleChoiceForAnotherType_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _service.CreateSettingsContext<TestWrongAttributeTypeSettings>());
    }

    [Fact]
    public void CreateSettingsContext_NullableProperty_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _service.CreateSettingsContext<TestNullableSettings>());
    }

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

    #region Helpers

    private void SetupLoad(Output<TestGameSettings> output)
        => _mockRepository.Setup(repository => repository.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(output);

    #endregion
}
