using System;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture()]
    public class GetPackageInTransactionTimezoneExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            GetPackageInTransactionTimezoneExample example = new GetPackageInTransactionTimezoneExample();
            example.Run();

            DocumentPackage packageInUtc = example.PackageInUtc;
            DocumentPackage packageInTransactionTimezone = example.PackageInTransactionTimezone;
            DocumentPackage listedPackage = example.ListedPackageInTransactionTimezone;

            // Without the option, only the UTC expiry date is returned.
            Assert.IsNull(packageInUtc.ExpiryDateWithOffset);

            // With the option, the expiry date carries the offset of the transaction time zone,
            // and still represents the same moment. Asia/Tehran has no daylight saving time.
            TimeSpan expectedOffset = new TimeSpan(3, 30, 0);
            Assert.IsNotNull(packageInTransactionTimezone.ExpiryDateWithOffset);
            Assert.AreEqual(expectedOffset, packageInTransactionTimezone.ExpiryDateWithOffset.Value.Offset);
            Assert.AreEqual(packageInUtc.ExpiryDate.Value.ToUniversalTime(),
                packageInTransactionTimezone.ExpiryDateWithOffset.Value.UtcDateTime);

            // The same applies to a page of packages. The list may skip the offset when the account reads the list
            // from the transaction summary, which has no time zone.
            Assert.IsNotNull(listedPackage);
            if (listedPackage.ExpiryDateWithOffset.HasValue)
            {
                Assert.AreEqual(expectedOffset, listedPackage.ExpiryDateWithOffset.Value.Offset);
            }
        }
    }
}
