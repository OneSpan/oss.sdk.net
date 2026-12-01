using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// With APPROVAL_REQUIRED_BEFORE_SIGNING, finishing the uploads submits the required attachments for review and
    /// completes the optional ones, with or without a file: the sender does not review them.
    /// </summary>
    public class FlexibleAttachmentFlowOptionalAttachmentExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";
        public const string REFERENCE_LETTER = "Reference letter";

        public RequirementStatus requiredAfterFinish, optionalAfterFinish;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowOptionalAttachmentExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT), OptionalAttachment(REFERENCE_LETTER))));
            Upload(packageId, email1, SIGNER_ID, PASSPORT);

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            requiredAfterFinish = Status(packageId, email1, PASSPORT);
            optionalAfterFinish = Status(packageId, email1, REFERENCE_LETTER);
        }
    }
}
