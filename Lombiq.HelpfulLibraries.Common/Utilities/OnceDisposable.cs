using System;
using System.Threading.Tasks;

namespace Lombiq.HelpfulLibraries.Common.Utilities;

/// <summary>
/// A wrapper that ensures the <typeparamref name="T"/> service can only be disposed once. This is a cleaner alternative
/// to making the variable nullable and setting it to null upon disposal.
/// </summary>
public sealed class OnceDisposable<T> : IDisposable
    where T : IDisposable
{
    public T Value { get; }

    public bool IsDisposed { get; set; }

    public OnceDisposable(T value) =>
        Value = value;

    public static implicit operator OnceDisposable<T>(T value) => new(value);

    public void Dispose()
    {
        if (IsDisposed) return;

        IsDisposed = true;
        Value.Dispose();
    }
}

/// <summary>
/// A wrapper that ensures the <typeparamref name="T"/> service can only be asyncronously disposed once. This is a
/// cleaner alternative to making the variable nullable and setting it to null upon disposal.
/// </summary>
public sealed class OnceAsyncDisposable<T> : IAsyncDisposable
    where T : IAsyncDisposable
{
    public T Value { get; }

    public bool IsDisposed { get; set; }

    public OnceAsyncDisposable(T value) =>
        Value = value;

    public static implicit operator OnceAsyncDisposable<T>(T value) => new(value);

    public ValueTask DisposeAsync()
    {
        if (IsDisposed) return ValueTask.CompletedTask;

        IsDisposed = true;
        return Value.DisposeAsync();
    }
}
