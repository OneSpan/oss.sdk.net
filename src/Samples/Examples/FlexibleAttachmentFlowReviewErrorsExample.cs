using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The errors of the review flow (APPROVAL_REQUIRED_BEFORE_SIGNING): finishing without a file, the sender setting
    /// SUBMITTED, a decision on an attachment that changed since it was read (send back the version you read), and a
    /// rejection once signing is open. Finishing the uploads in a session that is not a signer's changes nothing.
    /// </summary>
    public class FlexibleAttachmentFlowReviewErrorsExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public string errorFinishWithoutFile, errorFinishBySender, errorSenderSetsSubmitted, errorOutdatedDecision, errorRejectAfterRelease;
        public RequirementStatus afterFinishBySender, afterOutdatedDecision, afterRejectAfterRelease;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowReviewErrorsExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
            errorFinishWithoutFile = ErrorOf(() => ossClient.FinishAttachmentUploads(packageId, SIGNER_ID));

            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            // The sender's session has no attachment to submit: the call succeeds and changes nothing.
            string senderSessionId = new AuthenticationClient(webpageUrl).GetSessionIdForSenderAuthenticationToken(
                ossClient.AuthenticationTokenService.CreateSenderAuthenticationToken(packageId));
            errorFinishBySender = ErrorOf(() => ossClient.AttachmentRequirementService.FinishAttachmentUploads(packageId, senderSessionId));
            afterFinishBySender = Status(packageId, email1, PASSPORT);
            // Only the signer submits, by finishing their uploads.
            Signer submitting = ReadSigner(packageId, email1);
            submitting.GetAttachmentRequirement(PASSPORT).Status = RequirementStatus.SUBMITTED;
            errorSenderSetsSubmitted = ErrorOf(() => ossClient.PackageService.UpdateSigner(packageId, submitting));

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            // A decision made on an attachment read before another change gets 409 outdatedDecision.
            Signer readBeforeRejection = ReadSigner(packageId, email1);
            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId, email1), PASSPORT, "Blurry");
            errorOutdatedDecision = ErrorOf(() => ossClient.AttachmentRequirementService.AcceptAttachment(packageId, readBeforeRejection, PASSPORT));
            afterOutdatedDecision = Status(packageId, email1, PASSPORT);

            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PASSPORT);
            // Signing is open: a required attachment can no longer be rejected.
            errorRejectAfterRelease = ErrorOf(() => ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId, email1), PASSPORT, "Too late"));
            afterRejectAfterRelease = Status(packageId, email1, PASSPORT);
        }
    }
}
