using System;
using System.IO;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// Helpers of the Flexible Attachment Flow examples. The account needs the Flexible Attachment Flow on.
    /// </summary>
    public abstract class FlexibleAttachmentFlowSample : SDKSample
    {
        public const string ATTACHMENT_FILE_NAME = "attachment.pdf";

        protected readonly byte[] attachmentFile = File.ReadAllBytes(DocumentPath());

        private static string DocumentPath()
        {
            return new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document.pdf").FullName;
        }

        protected static AttachmentRequirement RequiredAttachment(string name)
        {
            return AttachmentRequirementBuilder.NewAttachmentRequirementWithName(name)
                .WithDescription("Please upload your " + name + ".").IsRequiredAttachment().Build();
        }

        protected static AttachmentRequirement OptionalAttachment(string name)
        {
            return AttachmentRequirementBuilder.NewAttachmentRequirementWithName(name)
                .WithDescription("You can upload your " + name + ".").Build();
        }

        protected static Signer NewSigner(string email, string signerId, params AttachmentRequirement[] attachments)
        {
            SignerBuilder builder = SignerBuilder.NewSignerWithEmail(email)
                .WithFirstName("John")
                .WithLastName("Smith")
                .WithCustomId(signerId);
            foreach (AttachmentRequirement attachment in attachments)
            {
                builder.WithAttachmentRequirement(attachment);
            }
            return builder.Build();
        }

        /// <summary>
        /// A package with one document that each signer signs. A null attachmentFlow leaves the Task Order to the
        /// account default.
        /// </summary>
        protected DocumentPackage NewPackage(AttachmentFlow? attachmentFlow, params Signer[] signers)
        {
            DocumentPackageSettingsBuilder settings = DocumentPackageSettingsBuilder.NewDocumentPackageSettings();
            if (attachmentFlow.HasValue)
            {
                settings.WithAttachmentFlow(attachmentFlow.Value);
            }
            DocumentBuilder document = DocumentBuilder.NewDocumentNamed("document")
                .FromStream(File.OpenRead(DocumentPath()), DocumentType.PDF);
            int y = 100;
            foreach (Signer signer in signers)
            {
                document.WithSignature(SignatureBuilder.SignatureFor(signer.Email).OnPage(0).AtPosition(100, y).Build());
                y += 100;
            }
            PackageBuilder builder = PackageBuilder.NewPackageNamed(PackageName).WithSettings(settings).WithDocument(document.Build());
            foreach (Signer signer in signers)
            {
                builder.WithSigner(signer);
            }
            return builder.Build();
        }

        protected void Upload(PackageId packageId, string email, string signerId, string attachmentName)
        {
            string attachmentId = ReadSigner(packageId, email).GetAttachmentRequirement(attachmentName).Id;
            ossClient.UploadAttachment(packageId, attachmentId, ATTACHMENT_FILE_NAME, attachmentFile, signerId);
        }

        protected Signer ReadSigner(PackageId packageId, string email)
        {
            return ossClient.GetPackage(packageId).GetSigner(email);
        }

        protected RequirementStatus Status(PackageId packageId, string email, string attachmentName)
        {
            return ReadSigner(packageId, email).GetAttachmentRequirement(attachmentName).Status;
        }

        /// <summary>
        /// Runs the call and returns the messageKey of the error the server answered, or null when the call succeeded.
        /// </summary>
        protected static string ErrorOf(Action call)
        {
            try
            {
                call();
                return null;
            }
            catch (OssServerException e)
            {
                return e.ServerError.MessageKey;
            }
            catch (OssException e) when (e.InnerException is OssServerException inner)
            {
                return inner.ServerError.MessageKey;
            }
        }
    }
}
