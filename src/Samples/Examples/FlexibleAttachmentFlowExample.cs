using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;
using OneSpanSign.Sdk.Builder.Internal;

namespace SDK.Examples
{
    /// <summary>
    /// The Flexible Attachment Flow with the Task Order APPROVAL_REQUIRED_BEFORE_SIGNING: the signer uploads and
    /// submits their attachment, and the sender accepts it before the signer can sign. The account needs the
    /// Flexible Attachment Flow on.
    /// </summary>
    public class FlexibleAttachmentFlowExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowExample().Run();
        }

        public readonly string SIGNER_ID = "signerId";
        public readonly string ATTACHMENT_NAME = "Driver's license";
        public readonly string ATTACHMENT_FILE_NAME = "Driver's license.pdf";

        public AttachmentFlow? retrievedAttachmentFlow;
        public RequirementStatus statusAfterUpload, statusAfterFinish, statusAfterAccept;
        public int? versionAfterFinish;

        private Stream attachmentInputStream;

        public FlexibleAttachmentFlowExample()
        {
            this.attachmentInputStream = File.OpenRead(new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document-for-anchor-extraction.pdf").FullName);
        }

        override public void Execute()
        {
            Signer signer = SignerBuilder.NewSignerWithEmail(email1)
                .WithFirstName("John")
                .WithLastName("Smith")
                .WithCustomId(SIGNER_ID)
                .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(ATTACHMENT_NAME)
                    .WithDescription("Please upload a scanned copy of your driver's license.")
                    .IsRequiredAttachment()
                    .Build())
                .Build();

            DocumentPackage documentPackage = PackageBuilder.NewPackageNamed(PackageName)
                .WithSettings(DocumentPackageSettingsBuilder.NewDocumentPackageSettings()
                    .WithAttachmentFlow(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING))
                .WithSigner(signer)
                .WithDocument(DocumentBuilder.NewDocumentNamed("test document")
                    .FromStream(fileStream1, DocumentType.PDF)
                    .WithSignature(SignatureBuilder.SignatureFor(email1).Build())
                    .Build())
                .Build();

            packageId = ossClient.CreateAndSendPackage(documentPackage);
            retrievedPackage = ossClient.GetPackage(packageId);
            retrievedAttachmentFlow = retrievedPackage.Settings.AttachmentFlow;

            string attachmentId = retrievedPackage.GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Id;

            // The signer uploads the file: the requirement stays INCOMPLETE.
            ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME,
                new StreamDocumentSource(attachmentInputStream).Content(), SIGNER_ID);
            statusAfterUpload = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;

            // The signer finishes their uploads: the required requirement becomes SUBMITTED.
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            Signer signerAfterFinish = ossClient.GetPackage(packageId).GetSigner(email1);
            statusAfterFinish = signerAfterFinish.GetAttachmentRequirement(ATTACHMENT_NAME).Status;
            versionAfterFinish = signerAfterFinish.GetAttachmentRequirement(ATTACHMENT_NAME).Version;

            // The sender accepts it, with the signer as read, so its version goes back to the server.
            // The last required requirement accepted opens signing.
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, signerAfterFinish, ATTACHMENT_NAME);
            statusAfterAccept = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;
        }
    }
}
