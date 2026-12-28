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
    public async Task AddGameSettings_NoCustomRepository_KeepsAppliedSettingsInMemory()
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

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AddGameSettings_CustomRepository_IsUsedInsteadOfDefault(bool registerFirst)
    {
        // Arrange
        var repository = Mock.Of<ISettingsRepository<TestGameSettings>>();
        if (registerFirst)
        {
            _services.AddSingleton(repository);
        }

        // Act
        _services.AddGameSettings();

        // Assert
        if (!registerFirst)
        {
            _services.AddSingleton(repository);
        }
        Assert.Same(repository, _services.BuildServiceProvider().GetService<ISettingsRepository<TestGameSettings>>());
    }

    #endregion
}
