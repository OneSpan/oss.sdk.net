using System.Collections.Generic;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Creates a Remote Online Notarization (RON) package whose notary fields come from text tags in the document.
    ///
    /// The document holds one text tag for each of the 8 notary field types, all on the notary's role:
    ///
    ///   {{esl_notarySig:notary1:signature:size(200,40)}}
    ///   {{esl_name1:notary1:NotaryName:size(150,30)}}
    ///   {{esl_license1:notary1:NotaryCommissionNumber:size(150,30)}}
    ///   {{esl_expiry1:notary1:NotaryCommissionExpiryDate:size(150,30)}}
    ///   {{esl_jurisdiction1:notary1:NotaryJurisdiction:size(150,30)}}
    ///   {{esl_county1:notary1:NotaryCounty:size(150,30)}}
    ///   {{esl_country1:notary1:NotaryCountry:size(150,30)}}
    ///   {{esl_seal1:notary1:NotarySeal:size(100,100)}}
    ///   {{esl_statement1:notary1:RonStatement:size(300,40)}}
    ///   {{esl_signerSig:signer1:signature:size(200,40)}}
    ///
    /// A notary text tag accepts only the size and offset parameters, and the notary's role needs a signature in
    /// the document.
    ///
    /// The notary tags are extracted only when the package has a notary role, so the example sets the notary role
    /// when it creates the package. Without one, the tags stay in the document as plain text. The RonStatement tag
    /// is extracted only when the package is a Remote Online Notarization.
    ///
    /// The sender of the package is its notary. That user must be a notary of the account with a commission for
    /// Remote Online Notarization, and the account must have the notary and Remote Online Notarization features.
    ///
    /// The example leaves the package as a draft. A RON signing session takes place in a virtual room: see
    /// VirtualRoomExample to set one up before the package is sent.
    /// </summary>
    public class RonNotaryTextTagsExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new RonNotaryTextTagsExample().Run();
        }

        public readonly string DOCUMENT_NAME = "Document with notary text tags";
        public readonly string NOTARY_ROLE_ID = "notary1";
        public readonly string SIGNER_ROLE_ID = "signer1";
        public readonly string NOTARY_SIGNATURE_NAME = "notarySig";
        public readonly string SIGNER_SIGNATURE_NAME = "signerSig";

        /// <summary>
        /// The names of the fields that the 8 notary text tags of the document create.
        /// </summary>
        public readonly IList<string> NOTARY_FIELD_NAMES = new List<string>
        {
            "NotaryName",
            "NotaryLicenseNumber",
            "NotaryLicenseExpiryDate",
            "NotaryJurisdiction",
            "NotaryCounty",
            "NotaryCountry",
            "NotarySeal",
            "ronStatement"
        }.AsReadOnly();

        override public void Execute()
        {
            this.fileStream1 = File.OpenRead(new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document_with_ron_notary_text_tags.pdf").FullName);

            DocumentPackage superDuperPackage = PackageBuilder.NewPackageNamed(PackageName)
                .DescribedAs("This is a RON package created using OneSpan Sign SDK")
                .WithNotarized(true)
                .WithNotaryRoleId(NOTARY_ROLE_ID)
                .WithSettings(DocumentPackageSettingsBuilder.NewDocumentPackageSettings()
                    .WithRemoteOnlineNotarization())
                .WithSigner(SignerBuilder.NewSignerWithEmail(senderEmail)
                    .WithCustomId(NOTARY_ROLE_ID)
                    .WithFirstName("Nora")
                    .WithLastName("Notary"))
                .WithSigner(SignerBuilder.NewSignerWithEmail(email1)
                    .WithCustomId(SIGNER_ROLE_ID)
                    .WithFirstName("John")
                    .WithLastName("Smith"))
                .WithDocument(DocumentBuilder.NewDocumentNamed(DOCUMENT_NAME)
                    .FromStream(fileStream1, DocumentType.PDF)
                    .WithExtractionType(ExtractionType.TEXT_TAGS)
                    .EnableExtraction())
                .Build();

            packageId = ossClient.CreatePackageOneStep(superDuperPackage);
            retrievedPackage = ossClient.GetPackage(packageId);
        }
    }
}
