using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class InMemorySettingsRepositoryTests
{
    #region Variables

    private readonly InMemorySettingsRepository<TestGameSettings> _repository;

    #endregion

    #region Constructors

    public InMemorySettingsRepositoryTests()
    {
        _repository = new InMemorySettingsRepository<TestGameSettings>();
    }

    #endregion

    #region LoadAsync

    [Fact]
    public async Task LoadAsync_NothingSaved_ReturnsDataNotFound()
    {
        // Arrange

        // Act
        var output = await _repository.LoadAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(OutputStatus.DataNotFound, output.StatusCode.Status);
    }

    [Fact]
    public async Task LoadAsync_SettingsSaved_ReturnsSavedSettings()
    {
        // Arrange
        var settings = new TestGameSettings();
        await _repository.SaveAsync(settings, TestContext.Current.CancellationToken);

        // Act
        var output = await _repository.LoadAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Same(settings, output.Data);
    }

    #endregion

    #region SaveAsync

    [Fact]
    public async Task SaveAsync_Settings_ReturnsSavedSettings()
    {
        // Arrange
        var settings = new TestGameSettings();

        // Act
        var output = await _repository.SaveAsync(settings, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Same(settings, output.Data);
    }

    #endregion
}
