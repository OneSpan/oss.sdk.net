using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Registers a callback for the five Flexible Attachment Flow events and runs a review flow that fires each of them:
    /// ATTACHMENTS_SUBMITTED, ATTACHMENTS_REVIEW_REQUIRED, ATTACHMENT_REJECTED, ATTACHMENT_ACCEPTED and
    /// ATTACHMENTS_RELEASED. The callback URL comes from the environment variable FAF_CALLBACK_URL. The example removes
    /// the callback at the end.
    /// </summary>
    public class FlexibleAttachmentFlowCallbackExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string PASSPORT = "Passport";

        public readonly string callbackUrl = Environment.GetEnvironmentVariable("FAF_CALLBACK_URL");
        public List<NotificationEvent> registeredEvents;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowCallbackExample().Run();
        }

        override public void Execute()
        {
            EventNotificationConfig original = ossClient.EventNotificationService.GetEventNotificationConfig();
            try
            {
                ossClient.EventNotificationService.Register(EventNotificationConfigBuilder.NewEventNotificationConfig(callbackUrl)
                    .ForEvent(NotificationEvent.ATTACHMENTS_SUBMITTED)
                    .ForEvent(NotificationEvent.ATTACHMENTS_REVIEW_REQUIRED)
                    .ForEvent(NotificationEvent.ATTACHMENT_ACCEPTED)
                    .ForEvent(NotificationEvent.ATTACHMENT_REJECTED)
                    .ForEvent(NotificationEvent.ATTACHMENTS_RELEASED));
                registeredEvents = ossClient.EventNotificationService.GetEventNotificationConfig().NotificationEvents;

                packageId = ossClient.CreateAndSendPackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                    NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT))));
                Upload(packageId, email1, SIGNER_ID, PASSPORT);
                ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
                ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId, email1), PASSPORT, "Blurry");
                Upload(packageId, email1, SIGNER_ID, PASSPORT);
                ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
                ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId, email1), PASSPORT);
            }
            finally
            {
                if (original != null && original.Url != null)
                {
                    ossClient.EventNotificationService.Register(original);
                }
                else
                {
                    ossClient.EventNotificationService.Register(EventNotificationConfigBuilder.NewEventNotificationConfig(""));
                }
            }
        }
    }
}
