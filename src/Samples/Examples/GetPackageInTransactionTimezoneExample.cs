using System;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Example demonstrating how to retrieve the expiration date of a package in the transaction time zone,
    /// both for a single package and for a page of packages.
    /// </summary>
    /// <remarks>
    /// By default the expiration date is returned in UTC. With the useTransactionTimezone query parameter, it is also
    /// available with the offset of the package time zone through <see cref="DocumentPackage.ExpiryDateWithOffset"/>.
    /// </remarks>
    public class GetPackageInTransactionTimezoneExample : SDKSample
    {
        // A time zone without daylight saving time, so its offset is always +03:30
        public static readonly string PACKAGE_TIMEZONE_ID = "Asia/Tehran";

        public DocumentPackage PackageInUtc { get; private set; }
        public DocumentPackage PackageInTransactionTimezone { get; private set; }
        public DocumentPackage ListedPackageInTransactionTimezone { get; private set; }

        public static void Main(string[] args)
        {
            new GetPackageInTransactionTimezoneExample().Run();
        }

        override public void Execute()
        {
            DateTime createdFrom = DateTime.Now.AddMinutes(-1);

            DocumentPackage superDuperPackage = PackageBuilder.NewPackageNamed(PackageName)
                .DescribedAs("This is a package created using OneSpan Sign SDK")
                .WithTimezoneId(PACKAGE_TIMEZONE_ID)
                .ExpiresOn(DateTime.Now.AddMonths(1))
                .WithSigner(SignerBuilder.NewSignerWithEmail(email1)
                    .WithFirstName("John")
                    .WithLastName("Smith"))
                .WithDocument(DocumentBuilder.NewDocumentNamed("First Document")
                    .FromStream(fileStream1, DocumentType.PDF)
                    .WithSignature(SignatureBuilder.SignatureFor(email1)
                        .OnPage(0)
                        .AtPosition(100, 100)))
                .Build();

            packageId = ossClient.CreatePackage(superDuperPackage);

            // Default behaviour: the expiration date is returned in UTC
            PackageInUtc = ossClient.GetPackage(packageId);

            // The expiration date is returned in the transaction time zone
            PackageInTransactionTimezone = ossClient.GetPackage(packageId,
                PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().WithTransactionTimezone().Build());
            Console.WriteLine("Expiry date in the transaction time zone: " + PackageInTransactionTimezone.ExpiryDateWithOffset);

            // The same option applies to a page of packages
            PackageListOptions listOptions = PackageListOptionsBuilder.NewPackageListOptions()
                .WithStatus(DocumentPackageStatus.DRAFT)
                .WithDateRange(createdFrom, DateTime.Now.AddMinutes(1))
                .WithTransactionTimezone()
                .Build();
            Page<DocumentPackage> resultPage = ossClient.PackageService.GetPackagesWithOptions(new PageRequest(1), listOptions);
            foreach (DocumentPackage documentPackage in resultPage)
            {
                if (packageId.Id.Equals(documentPackage.Id.Id))
                {
                    ListedPackageInTransactionTimezone = documentPackage;
                }
            }
        }
    }
}
