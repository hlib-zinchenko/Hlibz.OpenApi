using System.ComponentModel;
using System.Reflection;

namespace Hlibz.OpenApi.Internal;

/// <summary>
/// The text of an explicit <see cref="DescriptionAttribute"/>, which wins over an XML summary:
/// someone wrote it for the API's readers on purpose.
/// </summary>
internal static class DescriptionAttributes
{
    /// <summary>Gets the text of the first of <paramref name="providers"/> with a non-empty <c>[Description]</c>.</summary>
    /// <param name="providers">Where to look, in order; <see langword="null"/>s are skipped.</param>
    /// <returns>The text, or <see langword="null"/> when none has one.</returns>
    public static string? Text(params ReadOnlySpan<ICustomAttributeProvider?> providers)
    {
        foreach (ICustomAttributeProvider? provider in providers)
        {
            if (provider?.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)
                    .OfType<DescriptionAttribute>()
                    .LastOrDefault()?.Description is { Length: > 0 } text)
            {
                return text;
            }
        }

        return null;
    }
}
