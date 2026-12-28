# OSK.Petra.Settings

Provides an engine-agnostic system for storing, retrieving, and applying game settings, such as graphics options, volume or
starting gold. You describe your settings with a plain class, and the library handles defaults, validation, undo, loading and
saving. It also describes each setting well enough for an engine integration to build a settings screen from it.

## Packages

| Package | What it contains |
|---|---|
| `OSK.Petra.Settings` | The engine-agnostic settings system |
| `OSK.Petra.Godot.Settings` | UI components that show settings in Godot |

## Concepts

- **Settings class**: A plain class with a public parameterless constructor. Every public property with a setter is a setting,
  and properties with another class as their type are groups of settings.
- `ISettingsService`: The entry point. It loads a settings class and opens a workspace for it.
- `ISettingsWorkspace<TSettings>`: Where settings are changed, then applied or undone together.
- `ISettingsContext` / `ISettingHandle`: The values being changed. A context holds a group of settings, and a handle holds one.
- `ISettingsRepository<TSettings>`: Loads and saves a settings class. Each class has its own, so player settings and the settings
  of a saved game can be stored in different places.
- `ISettingComponentProvider`: Creates the UI component for a setting. It's only needed to show settings to the player.

## Getting started

Describe your settings. The attributes are optional, and add names, defaults and validation:

```csharp
public class MyGameSettings
{
    public bool VSync { get; set; } = true;

    [NumericSetting<int>(Default = 500, Min = 0, Max = 10000)]
    public int StartingGold { get; set; }

    [SingleChoiceSetting<int>]
    [Choice<int>(Name = "30 FPS", Value = 30)]
    [Choice<int>(Name = "60 FPS", Value = 60, IsDefault = true)]
    public int FrameLimit { get; set; }

    [SettingGroup(Name = "Sound")]
    public AudioSettings Audio { get; set; } = new();
}

public class AudioSettings
{
    [NumericSetting<float>(Name = "Volume", Default = 0.5f, Min = 0, Max = 1)]
    public float MasterVolume { get; set; }
}
```

Register the services:

```csharp
services.AddGameSettings();
```

Then open a workspace, and use the settings:

```csharp
var output = await settingsService.OpenWorkspaceAsync<MyGameSettings>();
if (!output.IsSuccessful)
{
    // The settings couldn't be loaded
    return;
}

var workspace = output.Data;

// Use the settings the game starts with, and any that are applied later
UseSettings(workspace.GetCurrentSettings());
workspace.OnEvent += workspaceEvent =>
{
    if (workspaceEvent is SettingsAppliedEvent<MyGameSettings> applied)
    {
        UseSettings(applied.Settings);
    }
};

// Change values, then apply and save them, or go back to the last applied ones
var changes = workspace.Context.GetSettings();
changes.StartingGold = 1000;
var changeOutput = workspace.Context.ApplySettings(changes);

await workspace.ApplySettingsAsync();
workspace.UndoSettingChanges();
```

## Storing settings

By default settings are only kept in memory, so they're lost when the game closes. Implement a repository to store them:

```csharp
public class JsonSettingsRepository<TSettings> : ISettingsRepository<TSettings>
    where TSettings : class
{
    private readonly string _path = Path.Combine(AppContext.BaseDirectory, $"{typeof(TSettings).Name}.json");

    public async Task<Output<TSettings>> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_path))
        {
            return Out.DataNotFound<TSettings>();
        }

        var json = await File.ReadAllTextAsync(_path, cancellationToken);
        return Out.Success(JsonSerializer.Deserialize<TSettings>(json)!);
    }

    public async Task<Output<TSettings>> SaveAsync(TSettings settings, CancellationToken cancellationToken = default)
    {
        await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(settings), cancellationToken);
        return Out.Success(settings);
    }
}
```

```csharp
services.AddSingleton(typeof(ISettingsRepository<>), typeof(JsonSettingsRepository<>));
```

Return `DataNotFound` when nothing was saved yet, and the defaults are used. Any other failure is returned from
`OpenWorkspaceAsync`.

## Choices that are only known at runtime

Some choices can't be listed in attributes, such as the resolutions a screen supports. Set a `ChoiceProvider` to get them while
the game runs:

```csharp
public class GraphicsSettings
{
    [SingleChoiceSetting<string>(ChoiceProvider = typeof(ResolutionChoiceProvider))]
    public string Resolution { get; set; } = "";
}

public class ResolutionChoiceProvider(IScreen screen) : ISettingChoiceProvider<string>
{
    public IEnumerable<SettingChoice<string>> GetChoices()
        => screen.GetResolutions().Select(resolution => new SettingChoice<string>
        {
            Name = resolution,
            Value = resolution,
            IsDefault = resolution == screen.NativeResolution
        });
}
```

- `IScreen` is a service of your own here. The provider's dependencies come from the service collection, and the provider itself
  doesn't have to be registered.
- The choices are read each time a workspace is opened. A saved value that's no longer available is replaced by the default.
- A setting uses either a `ChoiceProvider` or `[Choice]` attributes, not both.

## Defaults and validation

- A default comes from the attribute when it's set there, otherwise from the property's initial value.
- A setting's default is always accepted, even if it wouldn't pass validation.
- Invalid saved values are replaced by their defaults, and reported in the workspace's `LoadErrors`.
- If saving fails, the changes aren't applied, but they stay in the workspace so you can try again or undo them.

## Supported types

`bool`, `string`, every number type, and single choice settings of any type. Classes and structs are groups of settings, unless
the property is a single choice setting. For another simple type, or a nullable one such as `int?`, register a
`SettingFactoryDescriptor` with your own `ISettingFactory`.

## Godot

1. Create a scene for each type of setting, with a `BooleanSettingComponent`, a `NumericSliderComponent` (for `float` settings), or
   your own class that extends `GodotSettingComponent<TSetting, TValue>`.
2. Create a `SettingComponentInformation` resource, with a `SettingTypeComponentDescriptor` for each scene. A descriptor can be
   limited to the settings of one class, or to one property. The first one that matches is used, so put those at the top.
3. Add a `GodotSettingsComponentProvider` node with that resource, and register it as the `ISettingComponentProvider`.
4. Register the services with `AddGodotGameSettings`, open a workspace, and add the components from `GetSettingsContainer` to your
   scene. They follow the values in the workspace, including when changes are undone or reset.

# Documentation
A [Docs Page](https://opensourcekingdom.github.io/OSK.Petra.Settings/index.html) is available to help with code search

# Contributions and Issues
Any and all contributions are appreciated! Please be sure to follow the branch naming convention OSK-{issue number}-{deliminated}-{branch}-{name} as current workflows rely on it for automatic issue closure. Please submit issues for discussion and tracking using the github issue tracker.
