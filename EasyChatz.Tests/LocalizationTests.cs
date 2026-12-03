using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Ardalis.Result;
using EasyChatz.Localization;
using EasyChatz.Services;
using Localize;

namespace EasyChatz.Tests;

public sealed class LocalizationTests
{
    [Fact]
    public void Every_culture_covers_the_catalog()
    {
        var keys = CatalogKeys();
        Assert.NotEmpty(keys);

        var packs = typeof(EasyChatzStrings).Assembly.GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToList();

        Assert.Equal(25, packs.Count);
        var invariant = packs.Single(pack => string.IsNullOrEmpty(pack.CultureCode));
        var english = packs.Single(pack => pack.CultureCode == "en");

        foreach (string key in keys)
        {
            Assert.False(string.IsNullOrWhiteSpace(invariant.LocalizedStrings[key]));
            Assert.Equal(invariant.LocalizedStrings[key], english.LocalizedStrings[key]);
        }

        foreach (var pack in packs)
        {
            foreach (string key in keys)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? text), $"{pack.CultureCode ?? "invariant"} {key}");
                Assert.False(string.IsNullOrWhiteSpace(text));
                Assert.Equal(Placeholders(invariant.LocalizedStrings[key]), Placeholders(text!));
            }
        }

        string Text(string culture, string key)
        {
            return packs.Single(pack => pack.CultureCode == culture).LocalizedStrings[key];
        }

        Assert.Equal("Enregistrer", Text("fr-FR", EasyChatzStrings.Common.Save));
        Assert.Equal("Sauvegarder", Text("fr-CA", EasyChatzStrings.Common.Save));
        Assert.Equal("Räume", Text("de-DE", EasyChatzStrings.Common.Rooms));
        Assert.Equal("Zimmer", Text("de-AT", EasyChatzStrings.Common.Rooms));
        Assert.Equal("Eliminar", Text("es-ES", EasyChatzStrings.Common.Delete));
        Assert.Equal("Borrar", Text("es-MX", EasyChatzStrings.Common.Delete));
        Assert.Equal("Salvar", Text("pt-BR", EasyChatzStrings.Common.Save));
        Assert.Equal("Guardar", Text("pt-PT", EasyChatzStrings.Common.Save));
        Assert.Equal("保存", Text("zh-Hans", EasyChatzStrings.Common.Save));
        Assert.Equal("儲存", Text("zh-Hant", EasyChatzStrings.Common.Save));
    }

    [Fact]
    public async Task Blank_room_name_follows_the_ui_culture()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            await using var database = await TestDatabase.CreateAsync();
            var created = await database.Chat.CreateRoomAsync("   ", TestContext.Current.CancellationToken);
            Assert.Equal(ResultStatus.Invalid, created.Status);
            Assert.Equal("Donnez un nom au salon.", created.GetDisplayMessage());
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static List<string> CatalogKeys() =>
        typeof(EasyChatzStrings).GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToList();

    private static List<string> Placeholders(string text) => Regex.Matches(text, @"\{(\d+)").Select(match => match.Groups[1].Value).ToList();
}