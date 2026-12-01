using System;
using System.Collections.Generic;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The Flexible Attachment Flow with the Task Order APPROVAL_REQUIRED_BEFORE_SIGNING: the signer uploads their
    /// attachments and finishes their uploads, and the sender accepts the required attachment before the signer can
    /// sign. The account needs the Flexible Attachment Flow on.
    /// </summary>
    public class FlexibleAttachmentFlowExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowExample().Run();
        }

        public readonly string SIGNER_ID = "signerId";
        public readonly string REQUIRED_ATTACHMENT = "Driver's license";
        public readonly string OPTIONAL_ATTACHMENT = "Reference letter";
        public readonly string ATTACHMENT_FILE_NAME = "Driver's license.pdf";

        public AttachmentFlow? retrievedAttachmentFlow;
        public RequirementStatus statusAfterUpload, statusAfterFinish, optionalStatusAfterFinish, statusAfterAccept;
        public int? versionAfterFinish;

        override public void Execute()
        {
            Signer signer = SignerBuilder.NewSignerWithEmail(email1)
                .WithFirstName("John")
                .WithLastName("Smith")
                .WithCustomId(SIGNER_ID)
                .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(REQUIRED_ATTACHMENT)
                    .WithDescription("Please upload a scanned copy of your driver's license.")
                    .IsRequiredAttachment()
                    .Build())
                .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(OPTIONAL_ATTACHMENT)
                    .WithDescription("You can upload a reference letter.")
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
            retrievedAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;

            // The signer uploads the file: the requirement stays INCOMPLETE.
            string attachmentId = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(REQUIRED_ATTACHMENT).Id;
            byte[] file = File.ReadAllBytes(new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document.pdf").FullName);
            ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, file, SIGNER_ID);
            statusAfterUpload = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(REQUIRED_ATTACHMENT).Status;

            // The signer finishes their uploads: the required attachment becomes SUBMITTED for the sender's review,
            // and the optional one becomes COMPLETE, with or without a file.
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            Signer signerAfterFinish = ossClient.GetPackage(packageId).GetSigner(email1);
            statusAfterFinish = signerAfterFinish.GetAttachmentRequirement(REQUIRED_ATTACHMENT).Status;
            optionalStatusAfterFinish = signerAfterFinish.GetAttachmentRequirement(OPTIONAL_ATTACHMENT).Status;
            versionAfterFinish = signerAfterFinish.GetAttachmentRequirement(REQUIRED_ATTACHMENT).Version;

            // The sender accepts it, with the signer as read, so its version goes back to the server.
            // Accepting the last required attachment opens signing.
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, signerAfterFinish, REQUIRED_ATTACHMENT);
            statusAfterAccept = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(REQUIRED_ATTACHMENT).Status;

            ossClient.SignDocuments(packageId, SIGNER_ID);
        }
    }
}
