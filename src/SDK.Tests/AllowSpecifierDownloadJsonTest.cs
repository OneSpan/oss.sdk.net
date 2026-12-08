using Newtonsoft.Json;
using NUnit.Framework;

namespace SDK.Tests
{
    // Checks the JSON wire form of allowSpecifierDownload: the key name, and that an unset value is not sent.
    [TestFixture]
    public class AllowSpecifierDownloadJsonTest
    {
        private const string Key = "allowSpecifierDownload";

        [Test]
        public void ReadTheAccountValueFromJson()
        {
            OneSpanSign.API.AccountPackageSettings settings =
                Deserialize<OneSpanSign.API.AccountPackageSettings>("{\"allowSpecifierDownload\":true}");

            Assert.AreEqual(true, settings.AllowSpecifierDownload);
        }

        [Test]
        public void ReadThePackageValueFromJson()
        {
            OneSpanSign.API.CeremonySettings settings =
                Deserialize<OneSpanSign.API.CeremonySettings>("{\"allowSpecifierDownload\":true}");

            Assert.AreEqual(true, settings.AllowSpecifierDownload);
        }

        [Test]
        public void SendTheAccountValueWithItsKey()
        {
            OneSpanSign.API.AccountPackageSettings settings = new OneSpanSign.API.AccountPackageSettings();
            settings.AllowSpecifierDownload = false;

            StringAssert.Contains("\"" + Key + "\":false", Serialize(settings));
        }

        [Test]
        public void SendThePackageValueWithItsKey()
        {
            OneSpanSign.API.CeremonySettings settings = new OneSpanSign.API.CeremonySettings();
            settings.AllowSpecifierDownload = true;

            StringAssert.Contains("\"" + Key + "\":true", Serialize(settings));
        }

        [Test]
        public void UnsetAccountValueIsNotSent()
        {
            StringAssert.DoesNotContain(Key, Serialize(new OneSpanSign.API.AccountPackageSettings()));
        }

        [Test]
        public void UnsetPackageValueIsNotSent()
        {
            StringAssert.DoesNotContain(Key, Serialize(new OneSpanSign.API.CeremonySettings()));
        }

        // The same settings as OssClient.configureJsonSerializationSettings.
        private static JsonSerializerSettings Settings()
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;
            settings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
            return settings;
        }

        private static string Serialize(object value)
        {
            return JsonConvert.SerializeObject(value, Settings());
        }

        private static T Deserialize<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json, Settings());
        }
    }
}
