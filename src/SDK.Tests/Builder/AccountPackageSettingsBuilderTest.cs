using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Tests
{
    public class AccountPackageSettingsBuilderTest
    {
        [Test]
        public void ShowSpecifierDownload()
        {
            AccountPackageSettingsBuilder builder = AccountPackageSettingsBuilder.NewAccountPackageSettings();
            AccountPackageSettings unset = builder.Build();
            Assert.IsFalse(unset.ShowSpecifierDownload.HasValue);
            AccountPackageSettings with = builder.WithShowSpecifierDownload().Build();
            Assert.IsTrue(with.ShowSpecifierDownload.HasValue);
            Assert.IsTrue(with.ShowSpecifierDownload.Value);
            AccountPackageSettings without = builder.WithoutShowSpecifierDownload().Build();
            Assert.IsTrue(without.ShowSpecifierDownload.HasValue);
            Assert.IsFalse(without.ShowSpecifierDownload.Value);
        }

        [Test]
        public void BuildKeepsTheOtherDefaults()
        {
            AccountPackageSettings settings = AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithShowSpecifierDownload()
                .WithShowNseLogoInIframe()
                .WithoutDeclineButton()
                .Build();

            Assert.IsTrue(settings.ShowSpecifierDownload.Value);
            Assert.IsTrue(settings.ShowNseLogoInIframe.Value);
            Assert.IsFalse(settings.DeclineButton.Value);
            Assert.IsFalse(settings.Ada.HasValue);
        }
    }
}
