using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// A package created from a template takes the Task Order of the template.
    /// </summary>
    public class FlexibleAttachmentFlowTemplateExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public PackageId templateId;
        public AttachmentFlow? templateAttachmentFlow, retrievedAttachmentFlow;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowTemplateExample().Run();
        }

        override public void Execute()
        {
            templateId = ossClient.CreateTemplate(NewPackage(AttachmentFlow.UPLOAD_BEFORE_SIGNING,
                NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
            templateAttachmentFlow = ossClient.GetPackage(templateId).Settings.AttachmentFlow;

            packageId = ossClient.CreatePackageFromTemplate(templateId, PackageName);
            retrievedAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;
        }
    }
}
