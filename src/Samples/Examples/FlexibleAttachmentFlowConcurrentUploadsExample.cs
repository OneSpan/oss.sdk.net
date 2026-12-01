using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Uploads sent together to one attachment requirement: one is saved and each other one gets 409 resourceConflict and
    /// saves nothing. Send the uploads to one attachment requirement one at a time, and send again on 409. Each saved
    /// upload changes the version of the attachment requirement.
    /// </summary>
    public class FlexibleAttachmentFlowConcurrentUploadsExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";
        public const int UPLOADS = 4;

        public readonly List<string> outcomes = new List<string>();
        public int? versionBefore, versionAfter;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowConcurrentUploadsExample().Run();
        }

        override public void Execute()
        {
            packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
            string attachmentId = ReadSigner(packageId, email1).GetAttachmentRequirement(PASSPORT).Id;
            versionBefore = ReadSigner(packageId, email1).GetAttachmentRequirement(PASSPORT).Version;

            List<Task<string>> uploads = new List<Task<string>>();
            for (int i = 0; i < UPLOADS; i++)
            {
                uploads.Add(Task.Run(() => ErrorOf(() =>
                    ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, attachmentFile, SIGNER_ID))));
            }
            foreach (Task<string> upload in uploads)
            {
                outcomes.Add(upload.Result);
            }
            versionAfter = ReadSigner(packageId, email1).GetAttachmentRequirement(PASSPORT).Version;
        }
    }
}
