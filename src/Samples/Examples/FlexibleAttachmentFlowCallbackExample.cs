using System;
using System.Collections.Generic;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Registers a callback for the five Flexible Attachment Flow events, then runs a review flow that fires them:
    /// ATTACHMENTS_SUBMITTED and ATTACHMENTS_REVIEW_REQUIRED when the signer finishes their uploads, ATTACHMENT_REJECTED
    /// and ATTACHMENT_ACCEPTED on the sender's decisions, and ATTACHMENTS_RELEASED when signing opens. The callback URL
    /// comes from the environment variable FAF_CALLBACK_URL. The example puts back the account's callback at the end.
    /// The account needs the Flexible Attachment Flow on.
    /// </summary>
    public class FlexibleAttachmentFlowCallbackExample : SDKSample
    {
        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowCallbackExample().Run();
        }

        public readonly string SIGNER_ID = "signerId";
        public readonly string ATTACHMENT_NAME = "Driver's license";
        public readonly string ATTACHMENT_FILE_NAME = "Driver's license.pdf";

        public readonly string callbackUrl = Environment.GetEnvironmentVariable("FAF_CALLBACK_URL");
        public List<NotificationEvent> registeredEvents;

        override public void Execute()
        {
            EventNotificationConfig original = ossClient.EventNotificationService.GetEventNotificationConfig();
            ossClient.EventNotificationService.Register(EventNotificationConfigBuilder.NewEventNotificationConfig(callbackUrl)
                .ForEvent(NotificationEvent.ATTACHMENTS_SUBMITTED)
                .ForEvent(NotificationEvent.ATTACHMENTS_REVIEW_REQUIRED)
                .ForEvent(NotificationEvent.ATTACHMENT_ACCEPTED)
                .ForEvent(NotificationEvent.ATTACHMENT_REJECTED)
                .ForEvent(NotificationEvent.ATTACHMENTS_RELEASED));
            try
            {
                registeredEvents = ossClient.EventNotificationService.GetEventNotificationConfig().NotificationEvents;

                Signer signer = SignerBuilder.NewSignerWithEmail(email1)
                    .WithFirstName("John")
                    .WithLastName("Smith")
                    .WithCustomId(SIGNER_ID)
                    .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(ATTACHMENT_NAME)
                        .WithDescription("Please upload a scanned copy of your driver's license.")
                        .IsRequiredAttachment()
                        .Build())
                    .Build();

                DocumentPackage documentPackage = PackageBuilder.NewPackageNamed(PackageName)
                    .WithSettings(DocumentPackageSettingsBuilder.NewDocumentPackageSettings()
                        .WithAttachmentFlow(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING))
                    .WithSigner(signer)
                    .WithDocument(DocumentBuilder.NewDocumentNamed("test document")
                        .FromStream(fileStream1, DocumentType.PDF)
                        .WithSignature(SignatureBuilder.SignatureFor(email1).Build())
                        .Build())
                    .Build();

                packageId = ossClient.CreateAndSendPackage(documentPackage);
                string attachmentId = ossClient.GetPackage(packageId).GetSigner(email1).GetAttachmentRequirement(ATTACHMENT_NAME).Id;
                byte[] file = File.ReadAllBytes(new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document.pdf").FullName);

                ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, file, SIGNER_ID);
                ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
                ossClient.AttachmentRequirementService.RejectAttachment(packageId, ossClient.GetPackage(packageId).GetSigner(email1),
                    ATTACHMENT_NAME, "The picture is blurry.");
                ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, file, SIGNER_ID);
                ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
                ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ossClient.GetPackage(packageId).GetSigner(email1), ATTACHMENT_NAME);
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
