using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// With APPROVAL_REQUIRED_BEFORE_SIGNING, signing opens for everyone only when the sender has accepted every required
    /// attachment of the package.
    /// </summary>
    public class FlexibleAttachmentFlowMultipleSignersExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER1_ID = "signer1Id";
        public const string SIGNER2_ID = "signer2Id";
        public const string PASSPORT = "Passport";
        public const string BANK_STATEMENT = "Bank statement";

        public string errorSignAfterFirstAcceptance, errorSigner1SignAfterRelease, errorSigner2SignAfterRelease;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowMultipleSignersExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER1_ID, RequiredAttachment(PASSPORT)),
                NewSigner(email2, SIGNER2_ID, RequiredAttachment(BANK_STATEMENT))));
            Upload(packageId, email1, SIGNER1_ID, PASSPORT);
            Upload(packageId, email2, SIGNER2_ID, BANK_STATEMENT);
            ossClient.FinishAttachmentUploads(packageId, SIGNER1_ID);
            ossClient.FinishAttachmentUploads(packageId, SIGNER2_ID);

            // Accepting the first signer's attachment does not open signing: the second one is still waiting.
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PASSPORT);
            errorSignAfterFirstAcceptance = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER1_ID));

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email2), BANK_STATEMENT);
            errorSigner1SignAfterRelease = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER1_ID));
            errorSigner2SignAfterRelease = ErrorOf(() => ossClient.SignDocuments(packageId, SIGNER2_ID));
        }
    }
}
