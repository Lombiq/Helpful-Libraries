namespace Lombiq.HelpfulLibraries.Common.Utilities;

/// <summary>
/// Helper methods for converting or parsing values.
/// </summary>
public static class ConversionHelpers
{
    public static bool? ParseBool(string? text) =>
        text is not null && bool.TryParse(text, out var value) ? value : null;

    /// <summary>
    /// Returns <see langword="true"/> if the provided <paramref name="text"/> parses as <see langword="true"/>
    /// according to <see cref="bool.TryParse(string, out bool)"/>.
    /// </summary>
    public static bool IsTrue(string? text) =>
        ParseBool(text) == true;
}
