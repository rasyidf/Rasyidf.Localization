using System.Collections.Generic;
using System.Globalization;

using Xunit;

namespace Rasyidf.Localization.Tests
{
    /// <summary>The WPF version, with the language files of its demo and one pack of its own.</summary>
    public sealed class WpfTests
    {
        private readonly LocalizationDictionary _pack = new() { CultureId = "fr-FR", EnglishName = "French" };

        public WpfTests()
        {
            LocalizationService.RegisteredPacks.Clear();
            LocalizationService.Current.Initialize();
            _pack.Data["24"] = new Dictionary<string, string> { ["Text"] = "Langue : {0}, nombre : {1}" };
            _pack.Data["25"] = new Dictionary<string, string> { ["Text"] = "Total : {0}" };
            StreamBase.RegisterPack(_pack);
        }

        [Theory]
        [InlineData("en-US", "Hello")]
        [InlineData("de-DE", "Hallo")]
        [InlineData("id-ID", "Halo")]
        [InlineData("jv-Latn-ID", "Halo")]
        [InlineData("it-IT", "Ciao")]
        public void Loads_the_files_of_the_demo(string culture, string hello)
        {
            LocalizationService.Current.Culture = CultureInfo.GetCultureInfo(culture);
            Assert.Equal(hello, "510,Content".Localize());
        }

        [Fact]
        public void A_text_with_bound_values_shows_them()
        {
            LocalizationService.Current.ChangeLanguage(_pack);
            Assert.Equal("Langue : fr-FR, nombre : 3", Convert(new LocalizationConverter("24", "Text", null), _pack, "fr-FR", 3));
            Assert.Equal("Default 3", Convert(new LocalizationConverter("99", "Text", "Default {0}"), _pack, 3));
        }

        [Fact]
        public void A_bound_uid_can_change()
        {
            LocalizationService.Current.ChangeLanguage(_pack);
            var converter = new LocalizationConverter("", "Text", "Default");
            Assert.Equal("Langue : a, nombre : b", Convert(converter, _pack, "24", "a", "b"));
            Assert.Equal("Total : a", Convert(converter, _pack, "25", "a", "b"));
            Assert.Equal("Default", Convert(converter, _pack, null));
        }

        // WPF passes no parameter unless a binding has one, and Tr sets none.
        private static object Convert(LocalizationConverter converter, params object[] values) =>
            converter.Convert(values, typeof(string), null, CultureInfo.InvariantCulture);
    }
}
