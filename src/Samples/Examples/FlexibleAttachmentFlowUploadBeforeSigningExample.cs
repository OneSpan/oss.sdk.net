using System;
using System.Collections.Generic;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The Flexible Attachment Flow with the Task Order UPLOAD_BEFORE_SIGNING: the signer uploads their required
    /// attachments and finishes their uploads before they can sign, with no sender review. The account needs the
    /// Flexible Attachment Flow on.
    /// </summary>
    public class FlexibleAttachmentFlowUploadBeforeSigningExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowUploadBeforeSigningExample().Run();
        }

        public readonly string SIGNER_ID = "signerId";
        public readonly string ATTACHMENT_NAME = "Driver's license";
        public readonly string ATTACHMENT_FILE_NAME = "Driver's license.pdf";

        public AttachmentFlow? retrievedAttachmentFlow;
        public RequirementStatus statusAfterUpload, statusAfterFinish;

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
                    .WithAttachmentFlow(AttachmentFlow.UPLOAD_BEFORE_SIGNING))
                .WithSigner(signer)
                .WithDocument(DocumentBuilder.NewDocumentNamed("test document")
                    .FromStream(fileStream1, DocumentType.PDF)
                    .WithSignature(SignatureBuilder.SignatureFor(email1).Build())
                    .Build())
                .Build();

            packageId = ossClient.CreateAndSendPackage(documentPackage);
            retrievedAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;

            // The signer uploads the required attachment: it stays INCOMPLETE until they finish their uploads.
            string attachmentId = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Id;
            byte[] file = File.ReadAllBytes(new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document.pdf").FullName);
            ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, file, SIGNER_ID);
            statusAfterUpload = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;

            // Finishing the uploads completes the attachment and opens signing.
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            statusAfterFinish = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;

            ossClient.SignDocuments(packageId, SIGNER_ID);
        }
    }
}
