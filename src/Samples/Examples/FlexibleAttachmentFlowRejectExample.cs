using System;
using System.Collections.Generic;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The Flexible Attachment Flow with the Task Order APPROVAL_REQUIRED_BEFORE_SIGNING: the sender rejects an
    /// attachment with a reason, the signer uploads a new file and finishes their uploads again, and the sender accepts
    /// it. The account needs the Flexible Attachment Flow on.
    /// </summary>
    public class FlexibleAttachmentFlowRejectExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowRejectExample().Run();
        }

        public readonly string SIGNER_ID = "signerId";
        public readonly string ATTACHMENT_NAME = "Proof of address";
        public readonly string ATTACHMENT_FILE_NAME = "Proof of address.pdf";
        public const string REJECTION_REASON = "The document is older than 3 months.";

        public RequirementStatus statusAfterReject, statusAfterNewUpload, statusAfterSecondFinish, statusAfterAccept;
        public string senderComment;

        override public void Execute()
        {
            Signer signer = SignerBuilder.NewSignerWithEmail(email1)
                .WithFirstName("John")
                .WithLastName("Smith")
                .WithCustomId(SIGNER_ID)
                .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(ATTACHMENT_NAME)
                    .WithDescription("Please upload a proof of address from the last 3 months.")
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
            string attachmentId = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Id;
            byte[] file = File.ReadAllBytes(new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document.pdf").FullName);

            ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, file, SIGNER_ID);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);

            // The sender rejects the attachment, with the reason the signer sees.
            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ossClient.GetPackage(packageId).GetSigner(email1),
                ATTACHMENT_NAME, REJECTION_REASON);
            Signer signerAfterReject = ossClient.GetPackage(packageId).GetSigner(email1);
            statusAfterReject = signerAfterReject.GetAttachmentRequirement(ATTACHMENT_NAME).Status;
            senderComment = signerAfterReject.GetAttachmentRequirement(ATTACHMENT_NAME).SenderComment;

            // The signer uploads a new file, which sets the requirement back to INCOMPLETE, and finishes again.
            ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, file, SIGNER_ID);
            statusAfterNewUpload = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            statusAfterSecondFinish = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ossClient.GetPackage(packageId).GetSigner(email1), ATTACHMENT_NAME);
            statusAfterAccept = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Status;
        }
    }
}
