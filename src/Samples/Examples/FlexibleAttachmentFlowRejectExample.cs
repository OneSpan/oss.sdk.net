using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// With APPROVAL_REQUIRED_BEFORE_SIGNING, the sender rejects an attachment with a reason; the signer uploads a new
    /// file and submits it again, and the sender accepts it. The accepted attachment stays locked.
    /// </summary>
    public class FlexibleAttachmentFlowRejectExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";
        public const string PROOF_OF_ADDRESS = "Proof of address";
        public const string REASON = "Older than 3 months";

        public RequirementStatus passportAfterReview, proofAfterReview, proofAfterNewUpload, proofAfterSecondFinish, proofAfterAccept;
        public string rejectReason, errorFinishBeforeNewFile, errorUploadToAccepted, errorDeleteFromAccepted, errorDeleteFromRejected,
            errorSignBeforeRelease, errorSignAfterRelease;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowRejectExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT), RequiredAttachment(PROOF_OF_ADDRESS))));
            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            Upload(packageId, email1, SIGNER_ID, PROOF_OF_ADDRESS);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);

            // The sender accepts one attachment and rejects the other, with the reason the signer sees.
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PASSPORT);
            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId, email1), PROOF_OF_ADDRESS, REASON);
            passportAfterReview = Status(packageId, email1, PASSPORT);
            proofAfterReview = Status(packageId, email1, PROOF_OF_ADDRESS);
            rejectReason = ReadSigner(packageId, email1).GetAttachmentRequirement(PROOF_OF_ADDRESS).SenderComment;

            // The signer cannot submit again before uploading a new file, and cannot change the accepted attachment.
            errorFinishBeforeNewFile = ErrorOf(() => ossClient.FinishAttachmentUploads(packageId, SIGNER_ID));
            errorUploadToAccepted = ErrorOf(() => Upload(packageId, email1, SIGNER_ID, PASSPORT));
            errorDeleteFromAccepted = ErrorOf(() => DeleteFirstFile(PASSPORT));
            // The signer can remove the file of the rejected attachment.
            errorDeleteFromRejected = ErrorOf(() => DeleteFirstFile(PROOF_OF_ADDRESS));

            Upload(packageId, email1, SIGNER_ID, PROOF_OF_ADDRESS);
            proofAfterNewUpload = Status(packageId, email1, PROOF_OF_ADDRESS);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            proofAfterSecondFinish = Status(packageId, email1, PROOF_OF_ADDRESS);
            errorSignBeforeRelease = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER_ID));

            // Accepting the last required attachment opens signing.
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PROOF_OF_ADDRESS);
            proofAfterAccept = Status(packageId, email1, PROOF_OF_ADDRESS);
            errorSignAfterRelease = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER_ID));
        }

        private void DeleteFirstFile(string attachmentName)
        {
            AttachmentRequirement attachment = ReadSigner(packageId, email1).GetAttachmentRequirement(attachmentName);
            ossClient.DeleteAttachmentFile(packageId, attachment.Id, attachment.Files[0].Id, SIGNER_ID);
        }
    }
}
