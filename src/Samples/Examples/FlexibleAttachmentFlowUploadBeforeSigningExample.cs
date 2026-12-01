using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// With UPLOAD_BEFORE_SIGNING, the signer uploads their required attachments before they can sign. There is no sender
    /// review: an upload completes the attachment. A rejected attachment blocks signing until the signer uploads a new
    /// file. With this Task Order the sender can also set the status of an attachment, as with UPLOAD_AFTER_SIGNING.
    /// </summary>
    public class FlexibleAttachmentFlowUploadBeforeSigningExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";
        public const string REFERENCE_LETTER = "Reference letter";

        public AttachmentFlow? retrievedAttachmentFlow;
        public RequirementStatus requiredAfterUpload, requiredAfterFinish, optionalAfterFinish, requiredAfterReject, requiredAfterSenderAccept,
            requiredAfterNewUpload;
        public string errorSignBeforeUpload, errorSignAfterReject, errorSignAfterNewUpload;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowUploadBeforeSigningExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.UPLOAD_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT), OptionalAttachment(REFERENCE_LETTER))));
            retrievedAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;

            errorSignBeforeUpload = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER_ID));

            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            requiredAfterUpload = Status(packageId, email1, PASSPORT);

            // Finishing the uploads changes no status with this Task Order.
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            requiredAfterFinish = Status(packageId, email1, PASSPORT);
            optionalAfterFinish = Status(packageId, email1, REFERENCE_LETTER);

            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId, email1), PASSPORT, "Expired");
            requiredAfterReject = Status(packageId, email1, PASSPORT);
            errorSignAfterReject = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER_ID));

            // The sender can accept the attachment again, then reject it.
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PASSPORT);
            requiredAfterSenderAccept = Status(packageId, email1, PASSPORT);
            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId, email1), PASSPORT, "Expired");

            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            requiredAfterNewUpload = Status(packageId, email1, PASSPORT);
            errorSignAfterNewUpload = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER_ID));
        }
    }
}
