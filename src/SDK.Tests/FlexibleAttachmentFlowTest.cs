using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Tests
{
    [TestFixture]
    public class FlexibleAttachmentFlowTest
    {
        private static readonly JsonSerializerSettings ClientSettings =
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };

        // AccountConfigClient.PatchAccountPackageSettings sends the SDK object with these settings.
        private static readonly JsonSerializerSettings AccountSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        [Test]
        public void PackageSettingsSendTheTaskOrder()
        {
            DocumentPackageSettings settings = DocumentPackageSettingsBuilder.NewDocumentPackageSettings()
                .WithAttachmentFlow(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING)
                .Build();

            OneSpanSign.API.PackageSettings api = settings.toAPIPackageSettings();

            Assert.AreEqual("APPROVAL_REQUIRED_BEFORE_SIGNING", api.Ceremony.AttachmentFlow);
            StringAssert.Contains("\"attachmentFlow\":\"APPROVAL_REQUIRED_BEFORE_SIGNING\"",
                JsonConvert.SerializeObject(api, ClientSettings));
        }

        [Test]
        public void PackageSettingsWithoutTaskOrderDoNotSendIt()
        {
            DocumentPackageSettings settings = DocumentPackageSettingsBuilder.NewDocumentPackageSettings().Build();

            OneSpanSign.API.PackageSettings api = settings.toAPIPackageSettings();

            Assert.IsNull(api.Ceremony.AttachmentFlow);
            StringAssert.DoesNotContain("attachmentFlow", JsonConvert.SerializeObject(api, ClientSettings));
        }

        [Test]
        public void ConverterSendsTheTaskOrder()
        {
            DocumentPackageSettings settings = DocumentPackageSettingsBuilder.NewDocumentPackageSettings()
                .WithAttachmentFlow(AttachmentFlow.UPLOAD_BEFORE_SIGNING)
                .Build();

            OneSpanSign.API.PackageSettings api = new DocumentPackageSettingsConverter(settings).toAPIPackageSettings();

            Assert.AreEqual("UPLOAD_BEFORE_SIGNING", api.Ceremony.AttachmentFlow);
        }

        [Test]
        public void PackageSettingsReadTheTaskOrder()
        {
            OneSpanSign.API.PackageSettings api = new OneSpanSign.API.PackageSettings();
            api.Ceremony = new OneSpanSign.API.CeremonySettings();
            api.Ceremony.AttachmentFlow = "UPLOAD_BEFORE_SIGNING";

            DocumentPackageSettings sdk = new DocumentPackageSettingsConverter(api).toSDKDocumentPackageSettings();

            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, sdk.AttachmentFlow);
        }

        [Test]
        public void AnUnknownTaskOrderIsReadAsNull()
        {
            Assert.IsNull(AttachmentFlowUtility.FromApiValue("SOME_FUTURE_FLOW"));
            Assert.IsNull(AttachmentFlowUtility.FromApiValue(null));
            Assert.AreEqual(AttachmentFlow.UPLOAD_AFTER_SIGNING, AttachmentFlowUtility.FromApiValue(" upload_after_signing "));
        }

        [Test]
        public void AccountPackageSettingsSendTheDefaultTaskOrderAsText()
        {
            AccountPackageSettings settings = AccountPackageSettingsBuilder.NewAccountPackageSettings()
                .WithAttachmentFlow(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING)
                .Build();

            StringAssert.Contains("\"attachmentFlow\":\"APPROVAL_REQUIRED_BEFORE_SIGNING\"",
                JsonConvert.SerializeObject(settings, AccountSettings));
        }

        [Test]
        public void AccountPackageSettingsWithoutTaskOrderDoNotSendIt()
        {
            // The server refuses a null attachmentFlow on the account package settings.
            AccountPackageSettings settings = AccountPackageSettingsBuilder.NewAccountPackageSettings().Build();

            StringAssert.DoesNotContain("attachmentFlow", JsonConvert.SerializeObject(settings, AccountSettings));
        }

        [Test]
        public void AccountPackageSettingsReadTheDefaultTaskOrder()
        {
            AccountPackageSettings known = JsonConvert.DeserializeObject<AccountPackageSettings>(
                "{\"attachmentFlow\":\"UPLOAD_BEFORE_SIGNING\"}", ClientSettings);
            AccountPackageSettings unknown = JsonConvert.DeserializeObject<AccountPackageSettings>(
                "{\"attachmentFlow\":\"SOME_FUTURE_FLOW\"}", ClientSettings);

            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, known.AttachmentFlow);
            Assert.IsNull(unknown.AttachmentFlow);
        }

        [Test]
        public void SubmittedIsARequirementStatus()
        {
            Assert.AreEqual(RequirementStatus.SUBMITTED, new RequirementStatusConverter("SUBMITTED").ToSDKRequirementStatus());
            Assert.AreEqual("SUBMITTED", new RequirementStatusConverter(RequirementStatus.SUBMITTED).ToAPIRequirementStatus());
        }

        [Test]
        public void TheVersionOfARequirementIsReadAndSentBack()
        {
            OneSpanSign.API.AttachmentRequirement api = JsonConvert.DeserializeObject<OneSpanSign.API.AttachmentRequirement>(
                "{\"id\":\"req1\",\"name\":\"Passport\",\"required\":true,\"status\":\"SUBMITTED\",\"version\":7}", ClientSettings);

            AttachmentRequirement sdk = new AttachmentRequirementConverter(api).ToSDKAttachmentRequirement();
            Assert.AreEqual(7, sdk.Version);
            Assert.AreEqual(RequirementStatus.SUBMITTED, sdk.Status);

            OneSpanSign.API.AttachmentRequirement sent = new AttachmentRequirementConverter(sdk).ToAPIAttachmentRequirement();
            Assert.AreEqual(7, sent.Version);
            StringAssert.Contains("\"version\":7", JsonConvert.SerializeObject(sent, ClientSettings));
        }

        [Test]
        public void ARequirementWithoutVersionDoesNotSendIt()
        {
            AttachmentRequirement sdk = AttachmentRequirementBuilder.NewAttachmentRequirementWithName("Passport").Build();

            OneSpanSign.API.AttachmentRequirement sent = new AttachmentRequirementConverter(sdk).ToAPIAttachmentRequirement();

            Assert.IsNull(sent.Version);
            StringAssert.DoesNotContain("version", JsonConvert.SerializeObject(sent, ClientSettings));
        }

        [Test]
        public void TheFlexibleAttachmentFlowEventsAreNotificationEvents()
        {
            string[] events = { "ATTACHMENTS_SUBMITTED", "ATTACHMENTS_REVIEW_REQUIRED", "ATTACHMENT_ACCEPTED",
                "ATTACHMENT_REJECTED", "ATTACHMENTS_RELEASED" };
            foreach (string name in events)
            {
                Assert.AreEqual(name, NotificationEvent.valueOf(name).getApiValue());
            }
        }
    }
}
