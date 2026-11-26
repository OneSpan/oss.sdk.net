using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Tests
{
    [TestFixture]
    public class AccountSystemSettingPropertiesTest
    {
        [Test]
        public void PatchPayloadLeavesOutTheReadOnlyDefault()
        {
            AccountSystemSettingProperties properties = new AccountSystemSettingProperties();
            properties.ExpiryWarningDays = 5;
            properties.ExpiryWarningDaysDefault = 4;

            string payload = SerializeAsPatchPayload(properties);

            StringAssert.DoesNotContain("expiryWarningDaysDefault", payload);
            StringAssert.Contains("\"expiryWarningDays\": 5", payload);
        }

        [Test]
        public void PatchPayloadWithoutTheValueLeavesOutTheField()
        {
            AccountSystemSettingProperties properties = new AccountSystemSettingProperties();
            properties.LoginSessionTimeout = 20;

            string payload = SerializeAsPatchPayload(properties);

            StringAssert.DoesNotContain("expiryWarningDays", payload);
        }

        [Test]
        public void ResponseWithoutTheFieldsParses()
        {
            AccountSystemSettingProperties properties = Deserialize("{\"loginSessionTimeout\":20}");

            Assert.AreEqual(20, properties.LoginSessionTimeout);
            Assert.IsNull(properties.ExpiryWarningDays);
            Assert.IsNull(properties.ExpiryWarningDaysDefault);
        }

        [Test]
        public void ResponseWithTheFieldsParses()
        {
            AccountSystemSettingProperties properties =
                Deserialize("{\"expiryWarningDays\":6,\"expiryWarningDaysDefault\":4}");

            Assert.AreEqual(6, properties.ExpiryWarningDays);
            Assert.AreEqual(4, properties.ExpiryWarningDaysDefault);
        }

        // The same settings as AccountConfigClient.PatchAccountSystemSettingProperties.
        private static string SerializeAsPatchPayload(AccountSystemSettingProperties properties)
        {
            return JsonConvert.SerializeObject(properties,
                new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(), Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Ignore
                });
        }

        // The same settings as OssClient, which AccountConfigClient.GetAccountSystemSettingProperties uses.
        private static AccountSystemSettingProperties Deserialize(string json)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;
            settings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
            return JsonConvert.DeserializeObject<AccountSystemSettingProperties>(json, settings);
        }
    }
}
