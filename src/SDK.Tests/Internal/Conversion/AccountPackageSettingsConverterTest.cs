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
                .WithShowSpecifierDownload()
                .WithShowNseLogoInIframe()
                .Build();

            OneSpanSign.API.AccountPackageSettings apiSettings = new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings();

            Assert.IsNotNull(apiSettings);
            Assert.IsTrue(apiSettings.ShowSpecifierDownload.Value);
            Assert.IsTrue(apiSettings.ShowNseLogoInIframe.Value);
        }

        [Test()]
        public void ConvertSDKToAPIWithoutShowSpecifierDownload()
        {
            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithoutShowSpecifierDownload()
                .Build();

            OneSpanSign.API.AccountPackageSettings apiSettings = new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings();

            Assert.IsTrue(apiSettings.ShowSpecifierDownload.HasValue);
            Assert.IsFalse(apiSettings.ShowSpecifierDownload.Value);
        }

        [Test()]
        public void ConvertSDKToAPIUnsetShowSpecifierDownload()
        {
            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = AccountPackageSettingsBuilder.NewAccountPackageSettings().Build();

            OneSpanSign.API.AccountPackageSettings apiSettings = new AccountPackageSettingsConverter(sdkSettings).ToAPIAccountPackageSettings();

            Assert.IsFalse(apiSettings.ShowSpecifierDownload.HasValue);
        }

        [Test()]
        public void ConvertAPIToSDK()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = new OneSpanSign.API.AccountPackageSettings();
            apiSettings.ShowSpecifierDownload = true;
            apiSettings.ShowNseLogoInIframe = false;

            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings();

            Assert.IsNotNull(sdkSettings);
            Assert.IsTrue(sdkSettings.ShowSpecifierDownload.Value);
            Assert.IsFalse(sdkSettings.ShowNseLogoInIframe.Value);
        }

        [Test()]
        public void ConvertAPIToSDKWithoutShowSpecifierDownload()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = new OneSpanSign.API.AccountPackageSettings();
            apiSettings.ShowSpecifierDownload = false;

            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings();

            Assert.IsTrue(sdkSettings.ShowSpecifierDownload.HasValue);
            Assert.IsFalse(sdkSettings.ShowSpecifierDownload.Value);
        }

        [Test()]
        public void ConvertAPIToSDKUnsetShowSpecifierDownload()
        {
            OneSpanSign.API.AccountPackageSettings apiSettings = new OneSpanSign.API.AccountPackageSettings();

            OneSpanSign.Sdk.AccountPackageSettings sdkSettings = new AccountPackageSettingsConverter(apiSettings).ToSDKAccountPackageSettings();

            Assert.IsFalse(sdkSettings.ShowSpecifierDownload.HasValue);
        }
    }
}
