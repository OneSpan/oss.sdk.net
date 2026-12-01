using System;
using System.Collections.Generic;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The account default Task Order: a new package that sets none takes it. The example sets the default back to
    /// UPLOAD_AFTER_SIGNING at the end. The account needs the Flexible Attachment Flow on.
    /// </summary>
    public class FlexibleAttachmentFlowAccountDefaultExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowAccountDefaultExample().Run();
        }

        public AttachmentFlow? accountDefault, retrievedAttachmentFlow;

        override public void Execute()
        {
            ossClient.AccountConfigService.PatchAccountPackageSettings(AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithAttachmentFlow(AttachmentFlow.UPLOAD_BEFORE_SIGNING)
                .Build());
            try
            {
                accountDefault = ossClient.AccountConfigService.GetAccountPackageSettings().AttachmentFlow;

                // The package does not set a Task Order.
                DocumentPackage documentPackage = PackageBuilder.NewPackageNamed(PackageName)
                    .WithSigner(SignerBuilder.NewSignerWithEmail(email1)
                        .WithFirstName("John")
                        .WithLastName("Smith")
                        .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName("Driver's license")
                            .WithDescription("Please upload a scanned copy of your driver's license.")
                            .IsRequiredAttachment()
                            .Build()))
                    .WithDocument(DocumentBuilder.NewDocumentNamed("test document")
                        .FromStream(fileStream1, DocumentType.PDF)
                        .WithSignature(SignatureBuilder.SignatureFor(email1).Build())
                        .Build())
                    .Build();
                packageId = ossClient.CreatePackage(documentPackage);
                retrievedAttachmentFlow = ossClient.GetPackage(packageId).Settings.AttachmentFlow;
            }
            finally
            {
                ossClient.AccountConfigService.PatchAccountPackageSettings(AccountPackageSettingsBuilder.NewAccountPackageSettings()
                    .WithAttachmentFlow(AttachmentFlow.UPLOAD_AFTER_SIGNING)
                    .Build());
            }
        }
    }
}
