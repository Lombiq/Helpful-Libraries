using Lombiq.HelpfulLibraries.OrchardCore.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Environment.Shell;
using OrchardCore.Environment.Shell.Scope;
using System.Net.Http;
using System.Threading.Tasks;

namespace System;

public static class ServiceProviderExtensions
{
    /// <summary>
    /// Executes <paramref name="asyncAction"/> in the specified shell's scope.
    /// </summary>
    public static Task WithShellScopeAsync(
        this IServiceProvider serviceProvider,
        Func<ShellScope, Task> asyncAction,
        string scopeName = ShellSettings.DefaultShellName) =>
        serviceProvider.GetRequiredService<IShellHost>().WithShellScopeAsync(asyncAction, scopeName);

    /// <summary>
    /// Executes <paramref name="asyncFunc"/> in the specified shell's scope and returns the resulting object.
    /// </summary>
    public static Task<T?> GetWithShellScopeAsync<T>(
        this IServiceProvider serviceProvider,
        Func<ShellScope, Task<T>> asyncFunc,
        string scopeName = ShellSettings.DefaultShellName) =>
        serviceProvider.GetRequiredService<IShellHost>().GetWithShellScopeAsync(asyncFunc, scopeName);

    /// <summary>
    /// Returns either the first registered <see cref="INotifier"/> implementation or a <see cref="NullNotifier"/>.
    /// </summary>
    public static INotifier GetNotifier(this IServiceProvider serviceProvider) =>
        serviceProvider.GetService<INotifier>() ?? new NullNotifier();

    /// <inheritdoc cref="GetNotifier(IServiceProvider)" />
    public static INotifier GetNotifier(this IHttpContextAccessor hca) =>
        hca.GetService<INotifier>() ?? new NullNotifier();
}
