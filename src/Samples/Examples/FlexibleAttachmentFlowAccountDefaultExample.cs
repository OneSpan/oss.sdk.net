using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The account default Task Order: a new package that sets none takes it. The example sets the default back to
    /// UPLOAD_AFTER_SIGNING at the end.
    /// </summary>
    public class FlexibleAttachmentFlowAccountDefaultExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public AttachmentFlow? accountDefault, retrievedAttachmentFlow;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowAccountDefaultExample().Run();
        }

        override public void Execute()
        {
            ossClient.AccountConfigService.PatchAccountPackageSettings(AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithAttachmentFlow(AttachmentFlow.UPLOAD_BEFORE_SIGNING)
                .Build());
            try
            {
                accountDefault = ossClient.AccountConfigService.GetAccountPackageSettings().AttachmentFlow;
                packageId = ossClient.CreateAndSendPackage(NewPackage(null, NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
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
