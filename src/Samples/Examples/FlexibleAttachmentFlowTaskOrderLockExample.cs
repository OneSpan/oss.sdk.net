using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Once a signer has started, the Task Order can no longer change: an update gets 400 taskOrderLocked, and sending the
    /// package keeps the stored Task Order. Finishing the uploads of a package that is no longer sent is refused.
    /// </summary>
    public class FlexibleAttachmentFlowTaskOrderLockExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public string errorFinishOnDraft, errorChangeTaskOrder;
        public AttachmentFlow? attachmentFlowAfterChange, attachmentFlowAfterSend;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowTaskOrderLockExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            // A signer session is opened while the package is sent.
            string signerSessionId = new AuthenticationClient(webpageUrl).GetSessionIdForSignerAuthenticationToken(
                ossClient.AuthenticationTokenService.CreateSignerAuthenticationToken(packageId, SIGNER_ID));

            ossClient.ChangePackageStatusToDraft(packageId);
            errorFinishOnDraft = ErrorOf(() => ossClient.AttachmentRequirementService.FinishAttachmentUploads(packageId, signerSessionId));

            // An update that keeps the status.
            DocumentPackage update = ossClient.GetPackage(packageId);
            update.Status = null;
            update.Settings.AttachmentFlow = AttachmentFlow.UPLOAD_AFTER_SIGNING;
            errorChangeTaskOrder = ErrorOf(() => ossClient.UpdatePackage(packageId, update));
            attachmentFlowAfterChange = ossClient.GetPackage(packageId).Settings.AttachmentFlow;

            // A send with another Task Order keeps the stored one.
            DocumentPackage send = ossClient.GetPackage(packageId);
            send.Status = DocumentPackageStatus.SENT;
            send.Settings.AttachmentFlow = AttachmentFlow.UPLOAD_AFTER_SIGNING;
            ossClient.UpdatePackage(packageId, send);
            attachmentFlowAfterSend = ossClient.GetPackage(packageId).Settings.AttachmentFlow;
        }
    }
}
