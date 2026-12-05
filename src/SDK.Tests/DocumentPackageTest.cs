using System;
using NUnit.Framework;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Tests
{
    [TestFixture]
    public class DocumentPackageTest
    {
        [Test]
        public void SetExpiryDateClearsExpiryDateWithOffset()
        {
            DocumentPackage documentPackage = PackageBuilder.NewPackageNamed("Test").Build();
            documentPackage.ExpiryDateWithOffset = new DateTimeOffset(2026, 10, 10, 19, 28, 47, new TimeSpan(3, 30, 0));

            documentPackage.ExpiryDate = DateTime.UtcNow;

            Assert.IsNull(documentPackage.ExpiryDateWithOffset, "Expiry date offset should be cleared.");
        }
    }
}
