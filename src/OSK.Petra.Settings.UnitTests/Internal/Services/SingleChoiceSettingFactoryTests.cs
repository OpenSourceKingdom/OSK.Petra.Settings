using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.UnitTests._Helpers;
using System.Reflection;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class SingleChoiceSettingFactoryTests
{
    #region Variables

    private readonly TestScreen _screen;
    private readonly ServiceCollection _services;

    #endregion

    #region Constructors

    public SingleChoiceSettingFactoryTests()
    {
        _screen = new TestScreen();
        _services = new ServiceCollection();
        _services.AddSingleton(_screen);
    }

    #endregion

    #region BuildSetting

    [Fact]
    public void BuildSetting_ProviderNotRegistered_CreatesItWithDependencies()
    {
        // Arrange

        // Act
        var setting = BuildResolutionSetting();

        // Assert
        Assert.Equal(_screen.Resolutions, setting.Choices.Select(choice => choice.Value));
        Assert.Equal(["1280 x 720", "1920 x 1080"], setting.Choices.Select(choice => choice.Name));
    }

    [Fact]
    public void BuildSetting_ProviderRegistered_UsesRegisteredProvider()
    {
        // Arrange
        var otherScreen = new TestScreen();
        otherScreen.Resolutions.Clear();
        otherScreen.Resolutions.Add(new(800, 600));
        _services.AddSingleton(new TestResolutionChoiceProvider(otherScreen));

        // Act
        var setting = BuildResolutionSetting();

        // Assert
        Assert.Equal([new TestResolution(800, 600)], setting.Choices.Select(choice => choice.Value));
    }

    [Fact]
    public void BuildSetting_ProviderMarksDefault_OverridesInitialValue()
    {
        // Arrange
        _screen.NativeResolution = new(1920, 1080);

        // Act
        var setting = BuildResolutionSetting(new TestResolution(1280, 720));

        // Assert
        Assert.Equal(new TestResolution(1920, 1080), setting.DefaultValue);
    }

    [Fact]
    public void BuildSetting_ProviderWithoutDefault_UsesMatchingInitialValue()
    {
        // Arrange

        // Act
        var setting = BuildResolutionSetting(new TestResolution(1920, 1080));

        // Assert
        Assert.Equal(new TestResolution(1920, 1080), setting.DefaultValue);
    }

    [Fact]
    public void BuildSetting_ProviderHasNoChoices_UsesTypeDefault()
    {
        // Arrange
        _screen.Resolutions.Clear();

        // Act
        var setting = BuildResolutionSetting();

        // Assert
        Assert.Empty(setting.Choices);
        Assert.Equal(default, setting.DefaultValue);
    }

    [Theory]
    [InlineData(typeof(TestMixedChoiceSettings))]
    [InlineData(typeof(TestWrongProviderSettings))]
    [InlineData(typeof(TestNoChoiceSettings))]
    public void BuildSetting_InvalidChoiceSource_ThrowsInvalidOperationException(Type settingsType)
    {
        // Arrange
        var property = settingsType.GetProperty("Number")!;
        var factory = new SingleChoiceSettingFactory<int>(_services.BuildServiceProvider());

        // Act/Assert
        Assert.Throws<InvalidOperationException>(() => factory.BuildSetting(property, 0, property.GetCustomAttribute<GameSettingAttribute>()));
    }

    #endregion

    #region Helpers

    private SingleChoiceSetting<TestResolution> BuildResolutionSetting(TestResolution initialValue = default)
    {
        var property = typeof(TestDisplaySettings).GetProperty(nameof(TestDisplaySettings.Resolution))!;
        var factory = new SingleChoiceSettingFactory<TestResolution>(_services.BuildServiceProvider());

        return (SingleChoiceSetting<TestResolution>)factory.BuildSetting(property, initialValue, property.GetCustomAttribute<GameSettingAttribute>());
    }

    #endregion
}
