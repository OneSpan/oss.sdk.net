using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Tests
{
    public class AccountPackageSettingsBuilderTest
    {
        [Test]
        public void AllowSpecifierDownload()
        {
            AccountPackageSettingsBuilder builder = AccountPackageSettingsBuilder.NewAccountPackageSettings();
            AccountPackageSettings unset = builder.Build();
            Assert.IsFalse(unset.AllowSpecifierDownload.HasValue);
            AccountPackageSettings with = builder.WithAllowSpecifierDownload().Build();
            Assert.IsTrue(with.AllowSpecifierDownload.HasValue);
            Assert.IsTrue(with.AllowSpecifierDownload.Value);
            AccountPackageSettings without = builder.WithoutAllowSpecifierDownload().Build();
            Assert.IsTrue(without.AllowSpecifierDownload.HasValue);
            Assert.IsFalse(without.AllowSpecifierDownload.Value);
        }

        [Test]
        public void BuildKeepsTheOtherDefaults()
        {
            AccountPackageSettings settings = AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithAllowSpecifierDownload()
                .WithShowNseLogoInIframe()
                .WithoutDeclineButton()
                .Build();

            Assert.IsTrue(settings.AllowSpecifierDownload.Value);
            Assert.IsTrue(settings.ShowNseLogoInIframe.Value);
            Assert.IsFalse(settings.DeclineButton.Value);
            Assert.IsFalse(settings.Ada.HasValue);
        }
    }
}
