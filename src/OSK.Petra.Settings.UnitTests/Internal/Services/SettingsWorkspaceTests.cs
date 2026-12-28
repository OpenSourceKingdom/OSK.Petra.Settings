using Moq;
using OSK.Operations.Outputs;
using OSK.Petra.Settings.Events;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class SettingsWorkspaceTests
{
    #region Variables

    private readonly Mock<ISettingsAdapter<TestGameSettings>> _mockAdapter;
    private readonly Mock<ISettingComponentProvider> _mockComponentProvider;
    private readonly List<SettingWorkspaceEvent> _events = [];
    private readonly SettingsWorkspace<TestGameSettings> _workspace;

    #endregion

    #region Constructors

    public SettingsWorkspaceTests()
    {
        _mockAdapter = new Mock<ISettingsAdapter<TestGameSettings>>();
        _mockAdapter.Setup(adapter => adapter.SaveAsync(It.IsAny<TestGameSettings>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestGameSettings settings, CancellationToken _) => Out.Success(settings));
        _mockComponentProvider = new Mock<ISettingComponentProvider>();

        _workspace = new SettingsWorkspace<TestGameSettings>(GameSettings.CreateSettingsContext<TestGameSettings>(), [], _mockAdapter.Object, _mockComponentProvider.Object, null);
        _workspace.OnEvent += _events.Add;
    }

    #endregion

    #region GetSettingsContainer

    [Fact]
    public void GetSettingsContainer_NoComponentProvider_ThrowsInvalidOperationException()
    {
        // Arrange
        var workspace = new SettingsWorkspace<TestGameSettings>(GameSettings.CreateSettingsContext<TestGameSettings>(), [], _mockAdapter.Object, null, null);

        // Act/Assert
        Assert.Throws<InvalidOperationException>(() => workspace.GetSettingsContainer());
    }

    [Fact]
    public void GetSettingsContainer_ProviderHasNoComponentForSomeSettings_LeavesThemOut()
    {
        // Arrange
        var goldComponent = Mock.Of<ISettingComponent>();
        var volumeComponent = Mock.Of<ISettingComponent>();
        SetupComponent(nameof(TestGameSettings.StartingGold), goldComponent);
        SetupComponent(nameof(TestAudioSettings.MasterVolume), volumeComponent);

        // Act
        var container = _workspace.GetSettingsContainer();

        // Assert
        Assert.Equal("Test Game Settings", container.Name);
        Assert.Same(goldComponent, Assert.Single(container.Components));
        var subContainer = Assert.Single(container.SubContainers);
        Assert.Equal("Audio", subContainer.Name);
        Assert.Same(volumeComponent, Assert.Single(subContainer.Components));
    }

    #endregion

    #region GetCurrentSettings

    [Fact]
    public void GetCurrentSettings_ChangesNotApplied_ReturnsLastAppliedSettings()
    {
        // Arrange
        ChangeGold(10);

        // Act
        var settings = _workspace.GetCurrentSettings();

        // Assert
        Assert.Equal(500, settings.StartingGold);
    }

    #endregion

    #region UndoSettingChanges

    [Fact]
    public async Task UndoSettingChanges_ChangedAfterApplying_RestoresLastAppliedSettings()
    {
        // Arrange
        ChangeGold(10);
        await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);
        ChangeGold(20);

        // Act
        _workspace.UndoSettingChanges();

        // Assert
        Assert.Equal(10, _workspace.Context.GetSettings().StartingGold);
    }

    [Fact]
    public async Task UndoSettingChanges_SaveFailed_RestoresSettingsFromBeforeTheChange()
    {
        // Arrange
        SetupFailedSave();
        ChangeGold(10);
        await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Act
        _workspace.UndoSettingChanges();

        // Assert
        Assert.Equal(500, _workspace.Context.GetSettings().StartingGold);
    }

    #endregion

    #region ApplySettingsAsync

    [Fact]
    public async Task ApplySettingsAsync_SaveSucceeds_UpdatesCurrentSettingsAndRaisesEvent()
    {
        // Arrange
        ChangeGold(10);

        // Act
        var output = await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Equal(10, _workspace.GetCurrentSettings().StartingGold);
        var appliedEvent = Assert.IsType<SettingsAppliedEvent<TestGameSettings>>(Assert.Single(_events));
        Assert.Equal(10, appliedEvent.Settings.StartingGold);
        _mockAdapter.Verify(adapter => adapter.SaveAsync(It.Is<TestGameSettings>(settings => settings.StartingGold == 10), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ApplySettingsAsync_SaveSucceeds_AppliesSettingsBeforeRaisingEvent()
    {
        // Arrange
        var calls = new List<string>();
        _mockAdapter.Setup(adapter => adapter.Apply(It.IsAny<TestGameSettings>()))
            .Callback((TestGameSettings settings) => calls.Add($"Apply {settings.StartingGold}"));
        _workspace.OnEvent += _ => calls.Add("Event");
        ChangeGold(10);

        // Act
        await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(["Apply 10", "Event"], calls);
    }

    [Fact]
    public async Task ApplySettingsAsync_SaveFails_DoesNotApplySettings()
    {
        // Arrange
        SetupFailedSave();
        ChangeGold(10);

        // Act
        await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Assert
        _mockAdapter.Verify(adapter => adapter.Apply(It.IsAny<TestGameSettings>()), Times.Never);
    }

    [Fact]
    public async Task ApplySettingsAsync_SaveFails_KeepsChangesWithoutApplyingThem()
    {
        // Arrange
        SetupFailedSave();
        ChangeGold(10);

        // Act
        var output = await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.False(output.IsSuccessful);
        Assert.Empty(_events);
        Assert.Equal(500, _workspace.GetCurrentSettings().StartingGold);
        Assert.Equal(10, _workspace.Context.GetSettings().StartingGold);
    }

    #endregion

    #region ApplyDefaultSettingsAsync

    [Fact]
    public async Task ApplyDefaultSettingsAsync_OtherSettingsApplied_SavesDefaultsAndRaisesEvent()
    {
        // Arrange
        ChangeGold(10);
        await _workspace.ApplySettingsAsync(TestContext.Current.CancellationToken);
        _events.Clear();

        // Act
        var output = await _workspace.ApplyDefaultSettingsAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(500, output.Data.StartingGold);
        Assert.Equal(500, _workspace.GetCurrentSettings().StartingGold);
        Assert.Single(_events);
    }

    #endregion

    #region Helpers

    private void ChangeGold(int gold)
        => _workspace.Context.ApplySettings(new TestGameSettings { StartingGold = gold, FrameLimit = 30 });

    private void SetupFailedSave()
        => _mockAdapter.Setup(adapter => adapter.SaveAsync(It.IsAny<TestGameSettings>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Out.InvalidRequest<TestGameSettings>("The disk is full."));

    private void SetupComponent(string propertyName, ISettingComponent component)
        => _mockComponentProvider.Setup(provider => provider.GetComponent(It.Is<ISettingHandle>(handle => handle.Property.Name == propertyName)))
            .Returns(component);

    #endregion
}
