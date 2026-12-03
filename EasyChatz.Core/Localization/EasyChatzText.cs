namespace EasyChatz.Localization;

/// <summary>Reads EasyChatz packs for the current UI culture. Used where a component cannot inject <see cref="IStringLocalizer"/>.</summary>
internal static class EasyChatzText
{
    private static readonly IStringLocalizer Text = new LanguagePackLocalizer([]);

    /// <summary>The pack text for <paramref name="key"/>.</summary>
    /// <param name="key">A key from <see cref="EasyChatzStrings"/>.</param>
    /// <returns>The text for the current UI culture.</returns>
    public static string Get(string key) => Text[key];

    /// <summary>The pack text for <paramref name="key"/>, with <paramref name="arguments"/> filled in.</summary>
    /// <param name="key">A key from <see cref="EasyChatzStrings"/>.</param>
    /// <param name="arguments">Values for the numbered placeholders.</param>
    /// <returns>The formatted text for the current UI culture.</returns>
    public static string Get(string key, params object[] arguments) => Text[key, arguments];
}