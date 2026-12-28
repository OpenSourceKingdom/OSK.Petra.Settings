using Microsoft.Extensions.DependencyInjection;
using Moq;
using OSK.Operations.Outputs;
using OSK.Petra.Settings.Events;
using OSK.Petra.Settings.Ports;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class SettingsProviderTests
{
    #region Variables

    private readonly Mock<ISettingsAdapter<TestGameSettings>> _mockAdapter;
    private readonly ISettingsService _service;
    private readonly ISettingsProvider<TestGameSettings> _provider;

    #endregion

    #region Constructors

    public SettingsProviderTests()
    {
        _mockAdapter = new Mock<ISettingsAdapter<TestGameSettings>>();
        _mockAdapter.Setup(adapter => adapter.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Out.Success(new TestGameSettings { StartingGold = 42, FrameLimit = 60 }));
        _mockAdapter.Setup(adapter => adapter.SaveAsync(It.IsAny<TestGameSettings>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestGameSettings settings, CancellationToken _) => Out.Success(settings));

        var serviceProvider = new ServiceCollection()
            .AddGameSettings()
            .AddSingleton(_mockAdapter.Object)
            .BuildServiceProvider();
        _service = serviceProvider.GetRequiredService<ISettingsService>();
        _provider = serviceProvider.GetRequiredService<ISettingsProvider<TestGameSettings>>();
    }

    #endregion

    #region GetCurrent

    [Fact]
    public void GetCurrent_NothingLoaded_ReturnsDefaults()
    {
        // Arrange

        // Act
        var settings = _provider.GetCurrent();

        // Assert
        Assert.Equal(500, settings.StartingGold);
        Assert.Same(settings, _provider.GetCurrent());
    }

    [Fact]
    public async Task GetCurrent_WorkspaceOpenedAfterDefaultsWereUsed_ReturnsLoadedSettings()
    {
        // Arrange
        _provider.GetCurrent();
        await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Act
        var settings = _provider.GetCurrent();

        // Assert
        Assert.Equal(42, settings.StartingGold);
    }

    [Fact]
    public async Task GetCurrent_ChangesAppliedInAnyWorkspace_ReturnsLatestAppliedSettings()
    {
        // Arrange
        var firstOutput = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);
        var secondOutput = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);
        secondOutput.Data.Context.ApplySettings(new TestGameSettings { StartingGold = 20, FrameLimit = 60 });
        await secondOutput.Data.ApplySettingsAsync(TestContext.Current.CancellationToken);
        firstOutput.Data.Context.ApplySettings(new TestGameSettings { StartingGold = 10, FrameLimit = 60 });
        await firstOutput.Data.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Act
        var settings = _provider.GetCurrent();

        // Assert
        Assert.Equal(10, settings.StartingGold);
    }

    [Fact]
    public async Task GetCurrent_ChangesNotApplied_ReturnsLoadedSettings()
    {
        // Arrange
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);
        output.Data.Context.ApplySettings(new TestGameSettings { StartingGold = 10, FrameLimit = 60 });

        // Act
        var settings = _provider.GetCurrent();

        // Assert
        Assert.Equal(42, settings.StartingGold);
    }

    [Fact]
    public async Task GetCurrent_SaveFailed_ReturnsLoadedSettings()
    {
        // Arrange
        _mockAdapter.Setup(adapter => adapter.SaveAsync(It.IsAny<TestGameSettings>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Out.InvalidRequest<TestGameSettings>("The disk is full."));
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);
        output.Data.Context.ApplySettings(new TestGameSettings { StartingGold = 10, FrameLimit = 60 });
        await output.Data.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Act
        var settings = _provider.GetCurrent();

        // Assert
        Assert.Equal(42, settings.StartingGold);
    }

    [Fact]
    public async Task GetCurrent_DuringAppliedEvent_ReturnsNewSettings()
    {
        // Arrange
        var output = await _service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);
        TestGameSettings? settings = null;
        output.Data.OnEvent += workspaceEvent => settings = workspaceEvent is SettingsAppliedEvent<TestGameSettings> ? _provider.GetCurrent() : null;
        output.Data.Context.ApplySettings(new TestGameSettings { StartingGold = 10, FrameLimit = 60 });

        // Act
        await output.Data.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(10, settings?.StartingGold);
    }

    #endregion
}
