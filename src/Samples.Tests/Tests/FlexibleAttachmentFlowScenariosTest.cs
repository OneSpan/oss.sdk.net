using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using NUnit.Framework;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The Flexible Attachment Flow scenarios, run against a server where the Flexible Attachment Flow is on for the
    /// account.
    /// </summary>
    [TestFixture]
    public class FlexibleAttachmentFlowScenariosTest
    {
        private const string SIGNER_ID = "fafSigner";
        private const string SECOND_SIGNER_ID = "fafSigner2";
        private const string REQUIRED = "Passport";
        private const string SECOND_REQUIRED = "Proof of address";
        private const string OPTIONAL = "Reference letter";
        private const string FILE_NAME = "attachment.pdf";

        private OssClient ossClient;
        private string signerEmail;
        private string secondSignerEmail;
        private string webpageUrl;
        private readonly List<PackageId> created = new List<PackageId>();
        private byte[] fileContent;

        private class Client : SDKSample
        {
            public override void Execute()
            {
            }
        }

        [SetUp]
        public void SetUp()
        {
            Client client = new Client();
            ossClient = client.OssClient;
            signerEmail = client.email1;
            secondSignerEmail = client.email2;
            webpageUrl = client.webpageUrl;
            created.Clear();
            fileContent = File.ReadAllBytes(DocumentPath());
        }

        [TearDown]
        public void DeleteCreatedPackages()
        {
            foreach (PackageId packageId in created)
            {
                try
                {
                    ossClient.PackageService.DeletePackage(packageId);
                }
                catch (Exception)
                {
                    // A completed package cannot be deleted; it stays on the account.
                }
            }
        }

        // Review flow (APPROVAL_REQUIRED_BEFORE_SIGNING)

        [Test]
        public void ReviewFlowHappyPathOpensSigningAtTheLastAcceptance()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);

            Upload(packageId, REQUIRED);
            AssertStatus(packageId, REQUIRED, RequirementStatus.INCOMPLETE);

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            AssertStatus(packageId, REQUIRED, RequirementStatus.SUBMITTED);

            ExpectError(() => ossClient.SignDocuments(packageId, SIGNER_ID), "error.validation.signing.attachmentsNotReleased");

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), REQUIRED);
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);

            ossClient.SignDocuments(packageId, SIGNER_ID);
        }

        [Test]
        public void ReviewFlowRejectReuploadResubmitAccept()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED, SECOND_REQUIRED);
            Upload(packageId, REQUIRED);
            Upload(packageId, SECOND_REQUIRED);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), REQUIRED);
            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId), SECOND_REQUIRED, "Older than 3 months");
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);
            AssertStatus(packageId, SECOND_REQUIRED, RequirementStatus.REJECTED);
            Assert.AreEqual("Older than 3 months", ReadSigner(packageId).GetAttachmentRequirement(SECOND_REQUIRED).SenderComment);

            // Finish before a new file is refused.
            ExpectError(() => ossClient.FinishAttachmentUploads(packageId, SIGNER_ID), "error.validation.attachments.rejectedNotReplaced");

            // The accepted requirement is locked.
            ExpectError(() => Upload(packageId, REQUIRED), "error.validation.attachments.lockedAfterSubmission");

            Upload(packageId, SECOND_REQUIRED);
            AssertStatus(packageId, SECOND_REQUIRED, RequirementStatus.INCOMPLETE);

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            AssertStatus(packageId, SECOND_REQUIRED, RequirementStatus.SUBMITTED);

            ExpectError(() => ossClient.SignDocuments(packageId, SIGNER_ID), "error.validation.signing.attachmentsNotReleased");

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), SECOND_REQUIRED);
            AssertStatus(packageId, SECOND_REQUIRED, RequirementStatus.COMPLETE);

            ossClient.SignDocuments(packageId, SIGNER_ID);
        }

        [Test]
        public void ReviewFlowRejectAfterReleaseIsRefused()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), REQUIRED);

            ExpectError(() => ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId), REQUIRED, "Too late"),
                "error.validation.attachments.alreadyReleased");
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);
        }

        [Test]
        public void ReviewFlowDecisionOnAnOutdatedVersionIsRefused()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);

            Signer stale = ReadSigner(packageId);
            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId), REQUIRED, "Blurry");

            ExpectError(() => ossClient.AttachmentRequirementService.AcceptAttachment(packageId, stale, REQUIRED),
                "error.conflict.attachments.outdatedDecision");
            AssertStatus(packageId, REQUIRED, RequirementStatus.REJECTED);
        }

        [Test]
        public void ReviewFlowFinishWithoutFileIsRefused()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);

            ExpectError(() => ossClient.FinishAttachmentUploads(packageId, SIGNER_ID), "error.validation.attachments.requiredFilesMissing");
            AssertStatus(packageId, REQUIRED, RequirementStatus.INCOMPLETE);
        }

        [Test]
        public void ReviewFlowFinishCompletesAnOptionalRequirementWithoutReview()
        {
            PackageId packageId = CreateAndSend(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                new[] { REQUIRED }, new[] { OPTIONAL }));
            Upload(packageId, REQUIRED);

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);

            AssertStatus(packageId, REQUIRED, RequirementStatus.SUBMITTED);
            AssertStatus(packageId, OPTIONAL, RequirementStatus.COMPLETE);
        }

        [Test]
        public void ReviewFlowOpensSigningOnlyWhenEverySignerIsAccepted()
        {
            PackageId packageId = CreateAndSend(TwoSignerPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, true, true));
            Upload(packageId, REQUIRED);
            UploadAs(packageId, secondSignerEmail, SECOND_SIGNER_ID, SECOND_REQUIRED);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            ossClient.FinishAttachmentUploads(packageId, SECOND_SIGNER_ID);

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), REQUIRED);
            // The first signer is accepted, but the package is not released until every required attachment is accepted.
            ExpectError(() => ossClient.SignDocuments(packageId, SIGNER_ID), "error.validation.signing.attachmentsNotReleased");

            ossClient.AttachmentRequirementService.AcceptAttachment(packageId,
                ossClient.GetPackage(packageId).GetSigner(secondSignerEmail), SECOND_REQUIRED);
            ossClient.SignDocuments(packageId, SIGNER_ID);
            ossClient.SignDocuments(packageId, SECOND_SIGNER_ID);
        }

        [Test]
        public void RequiredAttachmentOnARoleThatHasSignedIsRefused()
        {
            // The second signer has an optional attachment only, so the first signer's acceptance releases the package.
            PackageId packageId = CreateAndSend(TwoSignerPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, true, false));
            Upload(packageId, REQUIRED);
            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            ossClient.FinishAttachmentUploads(packageId, SECOND_SIGNER_ID);
            ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), REQUIRED);
            ossClient.SignDocuments(packageId, SECOND_SIGNER_ID);
            ossClient.ChangePackageStatusToDraft(packageId);

            Signer signed = ossClient.GetPackage(packageId).GetSigner(secondSignerEmail);
            signed.GetAttachmentRequirement(SECOND_REQUIRED).Required = true;
            ExpectError(() => ossClient.PackageService.UpdateSigner(packageId, signed), "error.validation.attachment.roleAlreadySigned");
        }

        [Test]
        public void TaskOrderIsLockedOnceASignerStarted()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);
            ossClient.ChangePackageStatusToDraft(packageId);

            // An update that does not change the status: the Task Order lock applies.
            DocumentPackage read = ossClient.GetPackage(packageId);
            read.Status = null;
            read.Settings.AttachmentFlow = AttachmentFlow.UPLOAD_AFTER_SIGNING;
            ExpectError(() => ossClient.UpdatePackage(packageId, read), "error.validation.attachment.taskOrderLocked");
            Assert.AreEqual(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, ossClient.GetPackage(packageId).Settings.AttachmentFlow);
        }

        [Test]
        public void ASendDoesNotChangeTheTaskOrder()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);
            ossClient.ChangePackageStatusToDraft(packageId);

            DocumentPackage read = ossClient.GetPackage(packageId);
            read.Status = DocumentPackageStatus.SENT;
            read.Settings.AttachmentFlow = AttachmentFlow.UPLOAD_AFTER_SIGNING;
            ossClient.UpdatePackage(packageId, read);

            Assert.AreEqual(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, ossClient.GetPackage(packageId).Settings.AttachmentFlow);
        }

        [Test]
        public void FinishOnAPackageThatIsNoLongerSentIsRefused()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);
            // The signer session is opened while the package is sent; a draft does not open one.
            string signerSessionId = new AuthenticationClient(webpageUrl).GetSessionIdForSignerAuthenticationToken(
                ossClient.AuthenticationTokenService.CreateSignerAuthenticationToken(packageId, SIGNER_ID));
            ossClient.ChangePackageStatusToDraft(packageId);

            ExpectError(() => ossClient.AttachmentRequirementService.FinishAttachmentUploads(packageId, signerSessionId),
                "error.validation.updateAttachments.notActivePackage");
            AssertStatus(packageId, REQUIRED, RequirementStatus.INCOMPLETE);
        }

        [Test]
        public void UploadsSentTogetherToOneRequirementAreSavedOrRefusedWithAConflict()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            string attachmentId = ReadSigner(packageId).GetAttachmentRequirement(REQUIRED).Id;
            int before = ReadSigner(packageId).GetAttachmentRequirement(REQUIRED).Version.Value;

            List<string> outcomes = Enumerable.Range(0, 4).Select(i => Task.Run(() =>
            {
                try
                {
                    ossClient.UploadAttachment(packageId, attachmentId, FILE_NAME, fileContent, SIGNER_ID);
                    return "saved";
                }
                catch (OssException e) when (e is OssServerException || e.InnerException is OssServerException)
                {
                    OssServerException server = e as OssServerException ?? (OssServerException)e.InnerException;
                    return server.ServerError.MessageKey;
                }
            })).ToList().Select(t => t.Result).ToList();

            int saved = outcomes.Count(o => o == "saved");
            Assert.AreEqual(outcomes.Count, saved + outcomes.Count(o => o == "error.conflict.resourceConflict"), string.Join(",", outcomes));
            Assert.IsTrue(saved > 0, string.Join(",", outcomes));
            // Each saved upload changes the version once.
            Assert.AreEqual(before + saved, ReadSigner(packageId).GetAttachmentRequirement(REQUIRED).Version.Value);
        }

        [Test]
        public void SenderCannotSetSubmitted()
        {
            PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);

            Signer read = ReadSigner(packageId);
            read.GetAttachmentRequirement(REQUIRED).Status = RequirementStatus.SUBMITTED;
            ExpectError(() => ossClient.PackageService.UpdateSigner(packageId, read), "error.validation.cannotChangeAttachmentStatus");
        }

        // Lean flow (UPLOAD_BEFORE_SIGNING)

        [Test]
        public void LeanFlowSigningWaitsForTheRequiredUpload()
        {
            PackageId packageId = Send(AttachmentFlow.UPLOAD_BEFORE_SIGNING, REQUIRED);

            ExpectError(() => ossClient.SignDocuments(packageId, SIGNER_ID), "error.validation.signing.attachmentsIncomplete");

            Upload(packageId, REQUIRED);
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);

            ossClient.SignDocuments(packageId, SIGNER_ID);
        }

        [Test]
        public void LeanFlowRejectedAttachmentBlocksSigningUntilReuploaded()
        {
            PackageId packageId = Send(AttachmentFlow.UPLOAD_BEFORE_SIGNING, REQUIRED);
            Upload(packageId, REQUIRED);

            ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId), REQUIRED, "Expired");
            AssertStatus(packageId, REQUIRED, RequirementStatus.REJECTED);
            ExpectError(() => ossClient.SignDocuments(packageId, SIGNER_ID), "error.validation.signing.attachmentsIncomplete");

            Upload(packageId, REQUIRED);
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);

            ossClient.SignDocuments(packageId, SIGNER_ID);
        }

        [Test]
        public void LeanFlowFinishChangesNoStatus()
        {
            PackageId packageId = CreateAndSend(NewPackage(AttachmentFlow.UPLOAD_BEFORE_SIGNING, new[] { REQUIRED }, new[] { OPTIONAL }));
            Upload(packageId, REQUIRED);

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);

            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);
            AssertStatus(packageId, OPTIONAL, RequirementStatus.INCOMPLETE);
        }

        // Upload after signing (default)

        [Test]
        public void UploadAfterSigningKeepsTodaysBehaviour()
        {
            PackageId packageId = Send(AttachmentFlow.UPLOAD_AFTER_SIGNING, REQUIRED);

            Upload(packageId, REQUIRED);
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);

            ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
            AssertStatus(packageId, REQUIRED, RequirementStatus.COMPLETE);
        }

        [Test]
        public void APackageWithoutTaskOrderGetsUploadAfterSigning()
        {
            PackageId packageId = Send(null, REQUIRED);
            Assert.AreEqual(AttachmentFlow.UPLOAD_AFTER_SIGNING, ossClient.GetPackage(packageId).Settings.AttachmentFlow);
        }

        // Template

        [Test]
        public void APackageFromATemplateTakesTheTemplateTaskOrder()
        {
            PackageId templateId = ossClient.CreateTemplate(NewPackage(AttachmentFlow.UPLOAD_BEFORE_SIGNING, new[] { REQUIRED }, new string[0]));
            created.Add(templateId);
            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, ossClient.GetPackage(templateId).Settings.AttachmentFlow);

            PackageId packageId = ossClient.CreatePackageFromTemplate(templateId, "FlexibleAttachmentFlowScenariosTest from template");
            created.Add(packageId);

            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, ossClient.GetPackage(packageId).Settings.AttachmentFlow);
        }

        // Account default

        [Test]
        public void ANewPackageTakesTheAccountDefault()
        {
            ossClient.AccountConfigService.PatchAccountPackageSettings(AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithAttachmentFlow(AttachmentFlow.UPLOAD_BEFORE_SIGNING)
                .Build());
            try
            {
                Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, ossClient.AccountConfigService.GetAccountPackageSettings().AttachmentFlow);

                PackageId packageId = Send(null, REQUIRED);
                Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, ossClient.GetPackage(packageId).Settings.AttachmentFlow);
            }
            finally
            {
                ossClient.AccountConfigService.PatchAccountPackageSettings(AccountPackageSettingsBuilder.NewAccountPackageSettings()
                    .WithAttachmentFlow(AttachmentFlow.UPLOAD_AFTER_SIGNING)
                    .Build());
            }
        }

        // eSigning only

        [Test]
        public void AnInPersonPackageFallsBackToUploadAfterSigningWhenSent()
        {
            DocumentPackage documentPackage = NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, new[] { REQUIRED }, new string[0]);
            documentPackage.Settings.EnableInPerson = true;

            PackageId packageId = CreateAndSend(documentPackage);

            Assert.AreEqual(AttachmentFlow.UPLOAD_AFTER_SIGNING, ossClient.GetPackage(packageId).Settings.AttachmentFlow);
        }

        // Callback events

        // Registers the callback URL of FAF_CALLBACK_URL for the five events, then runs a review flow that fires each
        // of them: the callback server receives ATTACHMENTS_SUBMITTED, ATTACHMENTS_REVIEW_REQUIRED, ATTACHMENT_REJECTED,
        // ATTACHMENT_ACCEPTED and ATTACHMENTS_RELEASED. Skipped when FAF_CALLBACK_URL is not set. Where the notification
        // service handles callbacks, the account needs the release flags saveCallbackConfigToNotificationService and
        // newNotificationService off.
        [Test]
        public void TheFlexibleAttachmentFlowEventsCanBeRegisteredAndFire()
        {
            string url = Environment.GetEnvironmentVariable("FAF_CALLBACK_URL");
            if (string.IsNullOrEmpty(url))
            {
                Assert.Ignore("FAF_CALLBACK_URL is not set");
            }
            EventNotificationConfig original = ossClient.EventNotificationService.GetEventNotificationConfig();
            try
            {
                ossClient.EventNotificationService.Register(EventNotificationConfigBuilder.NewEventNotificationConfig(url)
                    .ForEvent(NotificationEvent.ATTACHMENTS_SUBMITTED)
                    .ForEvent(NotificationEvent.ATTACHMENTS_REVIEW_REQUIRED)
                    .ForEvent(NotificationEvent.ATTACHMENT_ACCEPTED)
                    .ForEvent(NotificationEvent.ATTACHMENT_REJECTED)
                    .ForEvent(NotificationEvent.ATTACHMENTS_RELEASED));

                List<NotificationEvent> registered = ossClient.EventNotificationService.GetEventNotificationConfig().NotificationEvents;
                foreach (NotificationEvent expected in new[] { NotificationEvent.ATTACHMENTS_SUBMITTED, NotificationEvent.ATTACHMENTS_REVIEW_REQUIRED,
                    NotificationEvent.ATTACHMENT_ACCEPTED, NotificationEvent.ATTACHMENT_REJECTED, NotificationEvent.ATTACHMENTS_RELEASED })
                {
                    Assert.IsTrue(registered.Exists(e => e.ToString() == expected.ToString()), expected.ToString());
                }

                PackageId packageId = Send(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, REQUIRED);
                Upload(packageId, REQUIRED);
                ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
                ossClient.AttachmentRequirementService.RejectAttachment(packageId, ReadSigner(packageId), REQUIRED, "Blurry");
                Upload(packageId, REQUIRED);
                ossClient.FinishAttachmentUploads(packageId, SIGNER_ID);
                ossClient.AttachmentRequirementService.AcceptAttachment(packageId, ReadSigner(packageId), REQUIRED);
                Console.WriteLine("Flexible Attachment Flow events fired for package " + packageId.Id + " to " + url);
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

        // Send checks

        [Test]
        public void ReviewFlowWithoutRequiredAttachmentCannotBeSent()
        {
            DocumentPackage documentPackage = NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, new string[0], new[] { OPTIONAL });
            ExpectError(() => CreateAndSend(documentPackage), "error.validation.attachmentFlow.noRequiredAttachmentRequest");
        }

        [Test]
        public void LeanFlowWithoutAttachmentCannotBeSent()
        {
            DocumentPackage documentPackage = NewPackage(AttachmentFlow.UPLOAD_BEFORE_SIGNING, new string[0], new string[0]);
            ExpectError(() => CreateAndSend(documentPackage), "error.validation.attachmentFlow.noAttachmentRequest");
        }

        // Helpers

        private PackageId Send(AttachmentFlow? attachmentFlow, params string[] requiredAttachments)
        {
            return CreateAndSend(NewPackage(attachmentFlow, requiredAttachments, new string[0]));
        }

        private DocumentPackage NewPackage(AttachmentFlow? attachmentFlow, string[] requiredAttachments, string[] optionalAttachments)
        {
            SignerBuilder signerBuilder = SignerBuilder.NewSignerWithEmail(signerEmail)
                .WithFirstName("Alex")
                .WithLastName("Signer")
                .WithCustomId(SIGNER_ID);
            foreach (string name in requiredAttachments)
            {
                signerBuilder.WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(name)
                    .WithDescription("Upload " + name)
                    .IsRequiredAttachment()
                    .Build());
            }
            foreach (string name in optionalAttachments)
            {
                signerBuilder.WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(name)
                    .WithDescription("Upload " + name)
                    .Build());
            }

            DocumentPackageSettingsBuilder settings = DocumentPackageSettingsBuilder.NewDocumentPackageSettings();
            if (attachmentFlow.HasValue)
            {
                settings.WithAttachmentFlow(attachmentFlow.Value);
            }

            return PackageBuilder.NewPackageNamed("FlexibleAttachmentFlowScenariosTest " + DateTime.Now.ToString("HH:mm:ss"))
                .WithSettings(settings)
                .WithSigner(signerBuilder)
                .WithDocument(DocumentBuilder.NewDocumentNamed("document")
                    .FromStream(File.OpenRead(DocumentPath()), DocumentType.PDF)
                    .WithSignature(SignatureBuilder.SignatureFor(signerEmail).Build())
                    .Build())
                .Build();
        }

        private static string DocumentPath()
        {
            return new FileInfo(Directory.GetCurrentDirectory() + "/SampleDocuments/document.pdf").FullName;
        }

        private PackageId CreateAndSend(DocumentPackage documentPackage)
        {
            PackageId packageId = ossClient.CreateAndSendPackage(documentPackage);
            created.Add(packageId);
            return packageId;
        }

        // The second signer has SECOND_REQUIRED, required or optional, and a signature when secondSigns is true.
        private DocumentPackage TwoSignerPackage(AttachmentFlow attachmentFlow, bool secondSigns, bool secondRequired)
        {
            DocumentBuilder document = DocumentBuilder.NewDocumentNamed("document")
                .FromStream(File.OpenRead(DocumentPath()), DocumentType.PDF)
                .WithSignature(SignatureBuilder.SignatureFor(signerEmail).Build());
            if (secondSigns)
            {
                document.WithSignature(SignatureBuilder.SignatureFor(secondSignerEmail).OnPage(0).AtPosition(100, 300).Build());
            }
            AttachmentRequirementBuilder second = AttachmentRequirementBuilder.NewAttachmentRequirementWithName(SECOND_REQUIRED)
                .WithDescription("Upload " + SECOND_REQUIRED);
            if (secondRequired)
            {
                second.IsRequiredAttachment();
            }
            return PackageBuilder.NewPackageNamed("FlexibleAttachmentFlowScenariosTest " + DateTime.Now.ToString("HH:mm:ss"))
                .WithSettings(DocumentPackageSettingsBuilder.NewDocumentPackageSettings().WithAttachmentFlow(attachmentFlow))
                .WithSigner(SignerBuilder.NewSignerWithEmail(signerEmail).WithFirstName("Alex").WithLastName("Signer")
                    .WithCustomId(SIGNER_ID)
                    .WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName(REQUIRED)
                        .WithDescription("Upload " + REQUIRED).IsRequiredAttachment().Build()))
                .WithSigner(SignerBuilder.NewSignerWithEmail(secondSignerEmail).WithFirstName("Sam").WithLastName("Signer")
                    .WithCustomId(SECOND_SIGNER_ID)
                    .WithAttachmentRequirement(second.Build()))
                .WithDocument(document.Build())
                .Build();
        }

        private void UploadAs(PackageId packageId, string email, string signerId, string attachmentName)
        {
            string attachmentId = ossClient.GetPackage(packageId).GetSigner(email).GetAttachmentRequirement(attachmentName).Id;
            ossClient.UploadAttachment(packageId, attachmentId, FILE_NAME, fileContent, signerId);
        }

        private void Upload(PackageId packageId, string attachmentName)
        {
            string attachmentId = ReadSigner(packageId).GetAttachmentRequirement(attachmentName).Id;
            ossClient.UploadAttachment(packageId, attachmentId, FILE_NAME, fileContent, SIGNER_ID);
        }

        private Signer ReadSigner(PackageId packageId)
        {
            return ossClient.GetPackage(packageId).GetSigner(signerEmail);
        }

        private void AssertStatus(PackageId packageId, string attachmentName, RequirementStatus expected)
        {
            Assert.AreEqual(expected.ToString(), ReadSigner(packageId).GetAttachmentRequirement(attachmentName).Status.ToString());
        }

        private static void ExpectError(Action call, string messageKey)
        {
            try
            {
                call();
            }
            catch (OssServerException e)
            {
                Assert.AreEqual(messageKey, e.ServerError.MessageKey);
                return;
            }
            catch (OssException e) when (e.InnerException is OssServerException inner)
            {
                // Some SDK calls (UploadAttachment) wrap the server error in an OssException.
                Assert.AreEqual(messageKey, inner.ServerError.MessageKey);
                return;
            }
            Assert.Fail("Expected " + messageKey);
        }
    }
}
