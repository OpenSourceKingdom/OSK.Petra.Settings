using Microsoft.Extensions.DependencyInjection;
using Moq;
using OSK.Petra.Settings.Ports;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests;

public class ServiceCollectionExtensionsTests
{
    #region Variables

    private readonly ServiceCollection _services;

    #endregion

    #region Constructors

    public ServiceCollectionExtensionsTests()
    {
        _services = new ServiceCollection();
    }

    #endregion

    #region AddGameSettings

    [Fact]
    public async Task AddGameSettings_NoCustomAdapter_KeepsAppliedSettingsInMemory()
    {
        // Arrange
        _services.AddGameSettings();
        var service = _services.BuildServiceProvider().GetRequiredService<ISettingsService>();
        var firstOutput = await service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);
        firstOutput.Data.Context.ApplySettings(new TestGameSettings { StartingGold = 42, FrameLimit = 30 });
        await firstOutput.Data.ApplySettingsAsync(TestContext.Current.CancellationToken);

        // Act
        var secondOutput = await service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(42, secondOutput.Data.GetCurrentSettings().StartingGold);
    }

    [Fact]
    public async Task AddGameSettings_SavedChoiceNoLongerAvailable_UsesDefaultAndReportsError()
    {
        // Arrange
        var screen = new TestScreen();
        _services.AddGameSettings();
        _services.AddSingleton(screen);
        var service = _services.BuildServiceProvider().GetRequiredService<ISettingsService>();
        var firstOutput = await service.OpenWorkspaceAsync<TestDisplaySettings>(TestContext.Current.CancellationToken);
        firstOutput.Data.Context.ApplySettings(new TestDisplaySettings { Resolution = new(1920, 1080) });
        await firstOutput.Data.ApplySettingsAsync(TestContext.Current.CancellationToken);
        screen.Resolutions.Remove(new(1920, 1080));

        // Act
        var secondOutput = await service.OpenWorkspaceAsync<TestDisplaySettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(new TestResolution(1920, 1080), firstOutput.Data.GetCurrentSettings().Resolution);
        Assert.Equal(new TestResolution(1280, 720), secondOutput.Data.GetCurrentSettings().Resolution);
        Assert.Single(secondOutput.Data.LoadErrors);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddGameSettings_CustomAdapter_IsUsedInsteadOfDefault(bool registerFirst)
    {
        // Arrange
        var adapter = Mock.Of<ISettingsAdapter<TestGameSettings>>();
        if (registerFirst)
        {
            _services.AddSingleton(adapter);
        }

        // Act
        _services.AddGameSettings();

        // Assert
        if (!registerFirst)
        {
            _services.AddSingleton(adapter);
        }
        Assert.Same(adapter, _services.BuildServiceProvider().GetService<ISettingsAdapter<TestGameSettings>>());
    }

    #endregion

    #region AddSettings

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AddSettings_BeforeOrAfterAddGameSettings_LoadsFromAdapter(bool registerFirst)
    {
        // Arrange
        if (!registerFirst)
        {
            _services.AddGameSettings();
        }
        _services.AddSettings<TestGameSettings, TestGameSettingsAdapter>();
        if (registerFirst)
        {
            _services.AddGameSettings();
        }
        var service = _services.BuildServiceProvider().GetRequiredService<ISettingsService>();

        // Act
        var output = await service.OpenWorkspaceAsync<TestGameSettings>(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(42, output.Data.GetCurrentSettings().StartingGold);
    }

    #endregion
}
