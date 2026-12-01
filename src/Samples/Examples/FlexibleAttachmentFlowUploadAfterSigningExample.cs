using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// A package that sets no Task Order gets UPLOAD_AFTER_SIGNING: an upload completes the attachment, and finishing the
    /// uploads changes nothing.
    /// </summary>
    public class FlexibleAttachmentFlowUploadAfterSigningExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public AttachmentFlow? retrievedAttachmentFlow;
        public RequirementStatus afterUpload, afterFinish;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowUploadAfterSigningExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(null, NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
            retrievedAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;

            Upload(packageId, email1, SIGNER_ID, PASSPORT);
            afterUpload = Status(packageId, email1, PASSPORT);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            afterFinish = Status(packageId, email1, PASSPORT);
        }
    }
}
