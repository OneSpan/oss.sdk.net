using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The checks when a package with a before-signing Task Order is sent: it needs an attachment requirement, and with
    /// APPROVAL_REQUIRED_BEFORE_SIGNING a required one. The before-signing Task Orders apply to eSigning only: an
    /// in-person package gets UPLOAD_AFTER_SIGNING when it is sent.
    /// </summary>
    public class FlexibleAttachmentFlowSendChecksExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public string errorSendWithoutAttachment, errorSendReviewWithoutRequired;
        public AttachmentFlow? inPersonAttachmentFlow;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowSendChecksExample().Run();
        }

        override public void Execute()
        {
            errorSendWithoutAttachment = ErrorOf(() => ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.UPLOAD_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID))));
            errorSendReviewWithoutRequired = ErrorOf(() => ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, OptionalAttachment(PASSPORT)))));

            DocumentPackage inPerson = NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT)));
            inPerson.Settings.EnableInPerson = true;
            packageId = ossClient.CreateAndSendPackage(inPerson);
            inPersonAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;
        }
    }
}
