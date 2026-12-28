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

    private readonly Mock<ISettingsAdapter<TestGameSettings>> _mockAdapter;
    private readonly SettingsService _service;

    #endregion

    #region Constructors

    public SettingsServiceTests()
    {
        _mockAdapter = new Mock<ISettingsAdapter<TestGameSettings>>();

        var mockServiceProvider = new Mock<IServiceProvider>();
        mockServiceProvider.Setup(provider => provider.GetService(typeof(ISettingsAdapter<TestGameSettings>)))
            .Returns(_mockAdapter.Object);

        mockServiceProvider.Setup(provider => provider.GetService(typeof(IServiceProvider)))
            .Returns(mockServiceProvider.Object);

        _service = new SettingsService([], mockServiceProvider.Object);
    }

    #endregion

    #region OpenWorkspaceAsync

    [Fact]
    public async Task OpenWorkspaceAsync_AdapterHasSavedSettings_ReturnsWorkspaceWithSavedValues()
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
    public async Task OpenWorkspaceAsync_AdapterFails_ReturnsAdapterError()
    {
        // Arrange
        SetupLoad(Out.InvalidRequest<TestGameSettings>("The file is corrupt."));

        // Act
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(OutputStatus.InvalidRequest, output.StatusCode.Status);
    }

    [Fact]
    public async Task OpenWorkspaceAsync_SettingsLoaded_ConfiguresThenAppliesThem()
    {
        // Arrange
        var calls = new List<string>();
        SetupLoad(Out.Success(new TestGameSettings { StartingGold = 42, FrameLimit = 60 }));
        _mockAdapter.Setup(adapter => adapter.Configure(It.IsAny<ISettingsContext>()))
            .Callback((ISettingsContext context) => calls.Add($"Configure {context.GetEffectiveSettings<TestGameSettings>().StartingGold}"));
        _mockAdapter.Setup(adapter => adapter.Apply(It.IsAny<TestGameSettings>()))
            .Callback((TestGameSettings settings) => calls.Add($"Apply {settings.StartingGold}"));

        // Act
        await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(["Configure 42", "Apply 42"], calls);
    }

    [Fact]
    public async Task OpenWorkspaceAsync_NothingSaved_AppliesDefaults()
    {
        // Arrange
        SetupLoad(Out.DataNotFound<TestGameSettings>());

        // Act
        await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        _mockAdapter.Verify(adapter => adapter.Apply(It.Is<TestGameSettings>(settings => settings.StartingGold == 500)), Times.Once);
    }

    [Fact]
    public async Task OpenWorkspaceAsync_LoadFails_DoesNotApplySettings()
    {
        // Arrange
        SetupLoad(Out.InvalidRequest<TestGameSettings>("The file is corrupt."));

        // Act
        await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        _mockAdapter.Verify(adapter => adapter.Apply(It.IsAny<TestGameSettings>()), Times.Never);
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
    public void CreateSettingsContext_OverriddenAndPrivateSetterProperties_IncludesOverriddenPropertyOnce()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestPropertySettings>();

        // Assert
        Assert.Equal([nameof(TestPropertySettings.Lives)], context.Settings.Select(handle => handle.Property.Name));
    }

    [Fact]
    public void CreateSettingsContext_DefaultOnGeneralAttribute_UsesDefault()
    {
        // Arrange

        // Act
        var context = _service.CreateSettingsContext<TestPropertySettings>();

        // Assert
        Assert.Equal(5, context.GetSettings().Lives);
    }

    [Fact]
    public void CreateSettingsContext_StringWithoutAttribute_AcceptsAnyText()
    {
        // Arrange
        var context = _service.CreateSettingsContext<TestValueSettings<string>>();

        // Act
        var output = context.ApplySettings(new TestValueSettings<string> { Value = "My save, #2!" });

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Equal("My save, #2!", context.GetSettings().Value);
    }

    [Fact]
    public void CreateSettingsContext_CollectionProperty_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _service.CreateSettingsContext<TestValueSettings<List<int>>>());
    }

    [Fact]
    public void CreateSettingsContext_InterfaceProperty_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _service.CreateSettingsContext<TestValueSettings<IDisposable>>());
    }

    [Fact]
    public void CreateSettingsContext_StructWithoutSetters_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _service.CreateSettingsContext<TestValueSettings<DateTime>>());
    }

    [Fact]
    public void CreateSettingsContext_CustomFactoryForCollection_KeepsValue()
    {
        // Arrange
        var descriptor = new SettingFactoryDescriptor(typeof(TestValueSettingFactory<>), (type, _) => type == typeof(List<int>));
        var context = new SettingsService([descriptor], EmptyServiceProvider.Instance).CreateSettingsContext<TestValueSettings<List<int>>>();

        // Act
        context.ApplySettings(new TestValueSettings<List<int>> { Value = [1, 2] });

        // Assert
        Assert.Equal([1, 2], context.GetSettings().Value);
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
        => _mockAdapter.Setup(adapter => adapter.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(output);

    #endregion
}
