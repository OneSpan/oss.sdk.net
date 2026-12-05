using System;
using NUnit.Framework;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Tests
{
    [TestFixture]
    public class PackageListOptionsBuilderTest
    {
        [Test]
        public void BuildWithoutValuesLeavesEverythingUnset()
        {
            PackageListOptions options = PackageListOptionsBuilder.NewPackageListOptions().Build();

            Assert.IsFalse(options.Templates);
            Assert.IsNull(options.Status);
            Assert.IsNull(options.Visibility);
            Assert.IsNull(options.StartDate);
            Assert.IsNull(options.EndDate);
            Assert.IsNull(options.UseTransactionTimezone);
        }

        [Test]
        public void BuildWithSpecifiedValues()
        {
            DateTime start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime end = DateTime.UtcNow;

            PackageListOptions options = PackageListOptionsBuilder.NewPackageListOptions()
                .ForTemplates()
                .WithStatus("inbox")
                .WithVisibility(Visibility.ACCOUNT)
                .WithDateRange(start, end)
                .WithTransactionTimezone()
                .Build();

            Assert.IsTrue(options.Templates);
            Assert.AreEqual("inbox", options.Status);
            Assert.AreEqual(Visibility.ACCOUNT, options.Visibility);
            Assert.AreEqual(start, options.StartDate);
            Assert.AreEqual(end, options.EndDate);
            Assert.IsTrue(options.UseTransactionTimezone.Value);
        }

        [Test]
        public void WithPackageStatusSendsTheApiValue()
        {
            PackageListOptions options = PackageListOptionsBuilder.NewPackageListOptions()
                .WithStatus(DocumentPackageStatus.SENT)
                .Build();

            Assert.AreEqual("SENT", options.Status);
        }

        [Test]
        public void WithNullStatusThrows()
        {
            Assert.Throws<ArgumentNullException>(() =>
                PackageListOptionsBuilder.NewPackageListOptions().WithStatus((string) null));
            Assert.Throws<ArgumentNullException>(() =>
                PackageListOptionsBuilder.NewPackageListOptions().WithStatus((DocumentPackageStatus) null));
        }
    }
}
