using System;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Models;

public abstract class Setting<TValue, TOptions>: Setting<TValue>
    where TOptions: ISettingOptions
{
    #region Variables

    public TOptions Options { get; }

    #endregion

    #region Constructors

    protected Setting(string name, string? description, string? category, TValue? defaultValue, TOptions options) 
        : base(name, description, category, defaultValue)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        options.Validate();
        Options = options;
    }

    #endregion
}
