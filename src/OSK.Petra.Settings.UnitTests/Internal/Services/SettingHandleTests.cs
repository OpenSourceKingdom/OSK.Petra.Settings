using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests.Internal.Services;

public class SettingHandleTests
{
    #region Variables

    private readonly List<object?> _changes = [];
    private readonly SettingHandle<int> _handle;

    #endregion

    #region Constructors

    public SettingHandleTests()
    {
        var setting = new NumericSetting<int>("Starting Gold", 0, new() { Min = 1, Max = 10 });
        _handle = new SettingHandle<int>(setting, typeof(TestGameSettings).GetProperty(nameof(TestGameSettings.StartingGold))!);
        _handle.OnSettingChanged += _changes.Add;
    }

    #endregion

    #region SetValue

    [Fact]
    public void SetValue_ValidValue_ChangesValueAndRaisesEvent()
    {
        // Arrange

        // Act
        var output = _handle.SetValue(5);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Equal(5, _handle.CurrentValue);
        Assert.Equal([5], _changes);
    }

    [Fact]
    public void SetValue_SameValue_DoesNotRaiseEvent()
    {
        // Arrange
        _handle.SetValue(5);
        _changes.Clear();

        // Act
        var output = _handle.SetValue(5);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Empty(_changes);
    }

    [Theory]
    [InlineData(11)]
    [InlineData("5")]
    [InlineData(null)]
    public void SetValue_InvalidValue_ReturnsErrorAndKeepsValue(object? value)
    {
        // Arrange
        _handle.SetValue(5);
        _changes.Clear();

        // Act
        var output = _handle.SetValue(value);

        // Assert
        Assert.False(output.IsSuccessful);
        Assert.Equal(5, _handle.CurrentValue);
        Assert.Empty(_changes);
    }

    [Fact]
    public void SetValue_DefaultThatFailsValidation_IsAccepted()
    {
        // Arrange
        _handle.SetValue(5);

        // Act
        var output = _handle.SetValue(0);

        // Assert
        Assert.True(output.IsSuccessful);
        Assert.Equal(0, _handle.CurrentValue);
    }

    #endregion

    #region GetRawValue

    [Fact]
    public void GetRawValue_ValueChanged_ReturnsCurrentValue()
    {
        // Arrange
        _handle.SetValue(5);

        // Act
        var value = _handle.GetRawValue();

        // Assert
        Assert.Equal(5, value);
    }

    #endregion
}
