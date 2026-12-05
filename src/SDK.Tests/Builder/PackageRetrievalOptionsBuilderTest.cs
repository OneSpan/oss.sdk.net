using System.Collections.Generic;
using NUnit.Framework;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Tests
{
    [TestFixture]
    public class PackageRetrievalOptionsBuilderTest
    {
        [Test]
        public void BuildWithoutValuesLeavesEverythingUnset()
        {
            PackageRetrievalOptions options = PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().Build();

            Assert.IsNull(options.RawSignatureCapture);
            Assert.IsEmpty(options.Extensions);
            Assert.IsNull(options.UseTransactionTimezone);
        }

        [Test]
        public void BuildWithSpecifiedValues()
        {
            PackageRetrievalOptions options = PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions()
                .WithRawSignatureCapture()
                .WithExtensions(DocumentPackageRequestExtension.ALERTS)
                .WithTransactionTimezone()
                .Build();

            Assert.IsTrue(options.RawSignatureCapture.Value);
            CollectionAssert.AreEquivalent(new[] { DocumentPackageRequestExtension.ALERTS }, options.Extensions);
            Assert.IsTrue(options.UseTransactionTimezone.Value);
        }

        [Test]
        public void ExtensionsCannotBeChangedThroughTheReturnedSet()
        {
            PackageRetrievalOptions options = PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().Build();

            options.Extensions.Add(DocumentPackageRequestExtension.ALERTS);

            Assert.IsEmpty(options.Extensions);
        }

        [Test]
        public void SettingNullExtensionsLeavesThemEmpty()
        {
            PackageRetrievalOptions options = new PackageRetrievalOptions();

            options.Extensions = null;

            Assert.IsEmpty(options.Extensions);
        }
    }
}
