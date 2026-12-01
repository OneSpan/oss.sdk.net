using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// A required attachment cannot be added to a signer who has already signed: moving the package back to DRAFT and
    /// making their attachment required gets 400 roleAlreadySigned.
    /// </summary>
    public class FlexibleAttachmentFlowSignedRoleExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER1_ID = "signer1Id";
        public const string SIGNER2_ID = "signer2Id";
        public const string PASSPORT = "Passport";
        public const string REFERENCE_LETTER = "Reference letter";

        public string errorRequireAttachmentOfSignedRole;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowSignedRoleExample().Run();
        }

        override public void Execute()
        {
            // The second signer has an optional attachment only, so accepting the first signer's attachment opens signing.
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER1_ID, RequiredAttachment(PASSPORT)),
                NewSigner(email2, SIGNER2_ID, OptionalAttachment(REFERENCE_LETTER))));
            Upload(packageId, email1, SIGNER1_ID, PASSPORT);
            ossClient.FinishAttachmentUploads(packageId, SIGNER1_ID);
            ossClient.FinishAttachmentUploads(packageId, SIGNER2_ID);
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PASSPORT);
            ossClient.SignDocuments(packageId, SIGNER2_ID);
            ossClient.ChangePackageStatusToDraft(packageId);

            Signer signed = ReadSigner(packageId, email2);
            signed.GetAttachmentRequirement(REFERENCE_LETTER).Required = true;
            errorRequireAttachmentOfSignedRole = ErrorOf(() => ossClient.PackageService.UpdateSigner(packageId, signed));
        }
    }
}
