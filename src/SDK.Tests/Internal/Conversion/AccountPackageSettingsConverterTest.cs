using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Tests
{
    [TestFixture()]
    public class AccountPackageSettingsConverterTest
    {
        [Test()]
        public void ConvertNullSDKToAPI()
        {
            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = null;
            Assert.IsNull(new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings());
        }

        [Test()]
        public void ConvertNullAPIToSDK()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = null;
            Assert.IsNull(new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings());
        }

        [Test()]
        public void ConvertSDKToAPI()
        {
            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithAllowSpecifierDownload()
                .WithShowNseLogoInIframe()
                .Build();

            OneSpanSign.API.AccountPackageSettings apiSettings = new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings();

            Assert.IsNotNull(apiSettings);
            Assert.IsTrue(apiSettings.AllowSpecifierDownload.Value);
            Assert.IsTrue(apiSettings.ShowNseLogoInIframe.Value);
        }

        [Test()]
        public void ConvertSDKToAPIWithoutAllowSpecifierDownload()
        {
            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithoutAllowSpecifierDownload()
                .Build();

            OneSpanSign.API.AccountPackageSettings apiSettings = new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings();

            Assert.IsTrue(apiSettings.AllowSpecifierDownload.HasValue);
            Assert.IsFalse(apiSettings.AllowSpecifierDownload.Value);
        }

        [Test()]
        public void ConvertSDKToAPIUnsetAllowSpecifierDownload()
        {
            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = AccountPackageSettingsBuilder.NewAccountPackageSettings().Build();

            OneSpanSign.API.AccountPackageSettings apiSettings = new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings();

            Assert.IsFalse(apiSettings.AllowSpecifierDownload.HasValue);
        }

        [Test()]
        public void ConvertAPIToSDK()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = new OneSpanSign.API.AccountPackageSettings();
            apiSettings.AllowSpecifierDownload = true;
            apiSettings.ShowNseLogoInIframe = false;

            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings();

            Assert.IsNotNull(sdkSettings);
            Assert.IsTrue(sdkSettings.AllowSpecifierDownload.Value);
            Assert.IsFalse(sdkSettings.ShowNseLogoInIframe.Value);
        }

        [Test()]
        public void ConvertAPIToSDKWithoutAllowSpecifierDownload()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = new OneSpanSign.API.AccountPackageSettings();
            apiSettings.AllowSpecifierDownload = false;

            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings();

            Assert.IsTrue(sdkSettings.AllowSpecifierDownload.HasValue);
            Assert.IsFalse(sdkSettings.AllowSpecifierDownload.Value);
        }

        [Test()]
        public void ConvertAPIToSDKUnsetAllowSpecifierDownload()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = new OneSpanSign.API.AccountPackageSettings();

            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings();

            Assert.IsFalse(sdkSettings.AllowSpecifierDownload.HasValue);
        }
    }
}
