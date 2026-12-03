using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    // Requires the optionalSignerEmail account feature.
    public class SignersWithoutEmailExample : SDKSample
    {
        public static readonly string FIRST_SIGNER_ID = "firstSignerWithoutEmail";
        public static readonly string SECOND_SIGNER_ID = "secondSignerWithoutEmail";
        public static readonly string DOCUMENT_NAME = "First Document";

        public static void Main(string[] args)
        {
            new SignersWithoutEmailExample().Run();
        }

        public override void Execute()
        {
            DocumentPackage superDuperPackage = PackageBuilder.NewPackageNamed(PackageName)
                .DescribedAs("This example creates a package with two signers without email")
                .WithSigner(SignerBuilder.NewSignerWithoutEmail()
                    .WithCustomId(FIRST_SIGNER_ID)
                    .WithFirstName("John")
                    .WithLastName("Smith"))
                .WithSigner(SignerBuilder.NewSignerWithoutEmail()
                    .WithCustomId(SECOND_SIGNER_ID)
                    .WithFirstName("Jane")
                    .WithLastName("Doe"))
                .WithDocument(DocumentBuilder.NewDocumentNamed(DOCUMENT_NAME)
                    .FromStream(fileStream1, DocumentType.PDF)
                    .WithSignature(SignatureBuilder.SignatureFor(new Placeholder(FIRST_SIGNER_ID))
                        .OnPage(0)
                        .AtPosition(100, 100))
                    .WithSignature(SignatureBuilder.SignatureFor(new Placeholder(SECOND_SIGNER_ID))
                        .OnPage(0)
                        .AtPosition(100, 300)))
                .Build();

            packageId = ossClient.CreatePackage(superDuperPackage);
            retrievedPackage = ossClient.GetPackage(packageId);
        }
    }
}
