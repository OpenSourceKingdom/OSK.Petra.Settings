using System;

namespace OSK.Petra.Settings.Internal;

/// <summary>
/// Stands in for a container when settings are used without dependency injection.
/// </summary>
internal class EmptyServiceProvider : IServiceProvider
{
    #region Static

    public static readonly EmptyServiceProvider Instance = new();

    #endregion

    #region IServiceProvider

    public object? GetService(Type serviceType)
        => serviceType == typeof(IServiceProvider) ? this : null;

    #endregion
}
