using System;
using System.Collections.Generic;
using Moq;
using Newtonsoft.Json;
using NUnit.Framework;
using OneSpanSign.API;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;
using OneSpanSign.Sdk.Internal;
using OneSpanSign.Sdk.Models;
using OneSpanSign.Sdk.Services;

namespace SDK.Tests
{
    [TestFixture]
    public class PackageServiceTest
    {
        private const string BaseUrl = "http://baseurl";
        private const string PackageUid = "bw1FGkfWT7tf0X4r6bHUfvIblKQ=";

        private Mock<IRestClient> clientMock;
        private PackageService packageService;
        private string apiPath;
        private string postPath;

        [SetUp]
        public void Setup()
        {
            clientMock = new Mock<IRestClient>();
            packageService = new PackageService(clientMock.Object, BaseUrl, new JsonSerializerSettings());
            apiPath = BuildPackagePath(PackageUid);
            postPath = BuildLocalizeConsentPath(PackageUid);
        }

        [Test]
        public void HasLanguageChangedWhenLanguagesDifferConsentIsAttempted()
        {
            var existing = ApiPackage(PackageUid, "en");
            var updated = ApiPackage(PackageUid, "fr");
            var consentData = CreateConsentLocalizationData(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(existing))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>())).Returns(ToJson(consentData));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.IsNotNull(result.ConsentInfo);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SUCCESS, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.CONSENT_DOCUMENT_LOCALIZED_SUCCESSFULLY, result.ConsentInfo.Message);
            Assert.IsNotNull(result.ConsentInfo.ConsentData);
            Assert.IsNotNull(result.ConsentInfo.ConsentData.ConsentMetadata);
            Assert.AreEqual(PackageUid, result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Uid);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Properties.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Document.Language);

            clientMock.Verify(c => c.Post(postPath, It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void HasLanguageChangedWhenLanguagesSameConsentIsSkipped()
        {
            var package = ApiPackage(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(package))
                .Returns(ToJson(package));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SKIPPED, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.LANGUAGE_NOT_CHANGED, result.ConsentInfo.Message);
            clientMock.Verify(c => c.Post(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void HasLanguageChangedWhenCurrentLanguageIsNullConsentIsSkipped()
        {
            var existing = ApiPackage(PackageUid, "en");
            var updated = ApiPackage(PackageUid, null);

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(existing))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, null));

            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SKIPPED, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.LANGUAGE_NOT_CHANGED, result.ConsentInfo.Message);
            clientMock.Verify(c => c.Post(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void TryGetPackageWhenPackageExistsConsentProceedsWithCorrectData()
        {
            var existing = ApiPackage(PackageUid, "en");
            var updated = ApiPackage(PackageUid, "fr");
            var consentData = CreateConsentLocalizationData(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(existing))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>())).Returns(ToJson(consentData));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.IsNotNull(result.ConsentInfo);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SUCCESS, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.CONSENT_DOCUMENT_LOCALIZED_SUCCESSFULLY, result.ConsentInfo.Message);
            Assert.IsNotNull(result.ConsentInfo.ConsentData);
            Assert.IsNotNull(result.ConsentInfo.ConsentData.ConsentMetadata);
            Assert.AreEqual(PackageUid, result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Uid);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Properties.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Document.Language);
        }

        [Test]
        public void TryGetPackageWhenExceptionThrownReturnsNullAndConsentProceeds()
        {
            var updated = ApiPackage(PackageUid, "fr");
            var consentData = CreateConsentLocalizationData(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Throws(new Exception("failed to get existing package"))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>())).Returns(ToJson(consentData));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SUCCESS, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.CONSENT_DOCUMENT_LOCALIZED_SUCCESSFULLY, result.ConsentInfo.Message);
            Assert.IsNotNull(result.ConsentInfo.ConsentData);
            Assert.IsNotNull(result.ConsentInfo.ConsentData.ConsentMetadata);
            Assert.AreEqual(PackageUid, result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Uid);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Properties.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Document.Language);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenLanguageChangedConsentStatusIsSuccess()
        {
            var existing = ApiPackage(PackageUid, "en");
            var updated = ApiPackage(PackageUid, "fr");
            var consentData = CreateConsentLocalizationData(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(existing))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>())).Returns(ToJson(consentData));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            clientMock.Verify(c => c.Get(apiPath), Times.Exactly(2));
            clientMock.Verify(c => c.Put(apiPath, It.IsAny<string>()), Times.Once);
            clientMock.Verify(c => c.Post(postPath, It.IsAny<string>()), Times.Once);

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SUCCESS, result.ConsentInfo.Status);
            Assert.AreEqual(PackageUid, result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Uid);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Properties.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Document.Language);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenOldPackageGetFailsConsentStatusIsSuccess()
        {
            var updated = ApiPackage(PackageUid, "fr");
            var consentData = CreateConsentLocalizationData(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Throws(new Exception("failed to get existing package"))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>())).Returns(ToJson(consentData));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            clientMock.Verify(c => c.Get(apiPath), Times.Exactly(2));
            clientMock.Verify(c => c.Post(postPath, It.IsAny<string>()), Times.Once);

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.IsNotNull(result.ConsentInfo);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SUCCESS, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.CONSENT_DOCUMENT_LOCALIZED_SUCCESSFULLY, result.ConsentInfo.Message);
            Assert.IsNotNull(result.ConsentInfo.ConsentData);
            Assert.IsNotNull(result.ConsentInfo.ConsentData.ConsentMetadata);
            Assert.AreEqual(PackageUid, result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Uid);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.PackageInfo.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Properties.Language);
            Assert.AreEqual("fr", result.ConsentInfo.ConsentData.ConsentMetadata.Document.Language);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenUpdatedPackageGetFailsConsentIsSkipped()
        {
            var existing = ApiPackage(PackageUid, "en");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(existing))
                .Throws(new Exception("failed to get updated package"));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            clientMock.Verify(c => c.Post(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.IsNotNull(result.ConsentInfo);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SKIPPED, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.UPDATED_PACKAGE_NOT_AVAILABLE, result.ConsentInfo.Message);
            Assert.IsNull(result.ConsentInfo.ConsentData);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenLanguageNotChangedConsentIsSkipped()
        {
            var package = ApiPackage(PackageUid, "fr");

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(package))
                .Returns(ToJson(package));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            clientMock.Verify(c => c.Post(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.IsNotNull(result.ConsentInfo);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SKIPPED, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.LANGUAGE_NOT_CHANGED, result.ConsentInfo.Message);
            Assert.IsNull(result.ConsentInfo.ConsentData);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenPackageUpdateFailsThrowsOssException()
        {
            clientMock.Setup(c => c.Get(apiPath)).Returns(ToJson(ApiPackage(PackageUid, "fr")));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>()))
                .Throws(new Exception("failed to update package"));

            Assert.Throws<OssException>(() =>
                packageService.UpdatePackageAndLocalizeConsent(
                    new PackageId(PackageUid), ApiPackage(PackageUid, "fr")));
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenPackageUpdateFailsWithServerErrorThrowsOssServerException()
        {
            var serverError = new ServerError { Code = 400, Message = "validation error" };

            clientMock.Setup(c => c.Get(apiPath)).Returns(ToJson(ApiPackage(PackageUid, "fr")));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>()))
                .Throws(new OssServerException("server error", serverError, null));

            Assert.Throws<OssServerException>(() =>
                packageService.UpdatePackageAndLocalizeConsent(
                    new PackageId(PackageUid), ApiPackage(PackageUid, "fr")));
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenConsentAlreadyAcceptedConsentIsSkipped()
        {
            var existing = ApiPackageWithDefaultConsent(PackageUid, "en", isAccepted: true);
            var updated = ApiPackageWithDefaultConsent(PackageUid, "fr", isAccepted: true);

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(existing))
                .Returns(ToJson(updated));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), updated);

            clientMock.Verify(c => c.Post(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.SKIPPED, result.ConsentInfo.Status);
            Assert.AreEqual(ConsentLocalizationMessages.DEFAULT_DOCUMENT_CONSENT_ACCEPTED, result.ConsentInfo.Message);
            Assert.IsNull(result.ConsentInfo.ConsentData);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenDefaultConsentNotExistConsentStatusIsFailure()
        {
            var errorMessage = "The default document consent does not exist.";
            var serverError = new ServerError { Code = 422, Message = errorMessage };

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(ApiPackage(PackageUid, "en")))
                .Returns(ToJson(ApiPackage(PackageUid, "fr")));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>()))
                .Throws(new OssServerException("server error", serverError, null));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.FAILURE, result.ConsentInfo.Status);
            Assert.AreEqual(
                ConsentLocalizationMessages.FAILED_TO_LOCALIZE_DEFAULT_CONSENT_PREFIX + errorMessage,
                result.ConsentInfo.Message);
            Assert.IsNull(result.ConsentInfo.ConsentData);
        }

        [Test]
        public void UpdatePackageAndLocalizeConsentWhenConsentConfigNotFoundConsentStatusIsFailure()
        {
            var errorMessage = "Default document consent modification is not allowed: no localized consent template configuration found.";
            var serverError = new ServerError { Code = 422, Message = errorMessage };

            clientMock.SetupSequence(c => c.Get(apiPath))
                .Returns(ToJson(ApiPackage(PackageUid, "en")))
                .Returns(ToJson(ApiPackage(PackageUid, "fr")));
            clientMock.Setup(c => c.Put(apiPath, It.IsAny<string>())).Returns((string)null);
            clientMock.Setup(c => c.Post(postPath, It.IsAny<string>()))
                .Throws(new OssServerException("server error", serverError, null));

            var result = packageService.UpdatePackageAndLocalizeConsent(
                new PackageId(PackageUid), ApiPackage(PackageUid, "fr"));

            Assert.AreEqual(PackageUid, result.PackageUid);
            Assert.AreEqual(PackageUpdateWorkflowResult.Status.FAILURE, result.ConsentInfo.Status);
            Assert.AreEqual(
                ConsentLocalizationMessages.FAILED_TO_LOCALIZE_DEFAULT_CONSENT_PREFIX + errorMessage,
                result.ConsentInfo.Message);
            Assert.IsNull(result.ConsentInfo.ConsentData);
        }

        [Test]
        public void ForceUpdateDocumentMetadataPutsBareDataMapToMetadataEndpoint()
        {
            const string documentId = "doc1";
            var metadataPath = BuildDocumentMetadataPath(PackageUid, documentId);

            var package = OneSpanSign.Sdk.Builder.PackageBuilder.NewPackageNamed("Test Package")
                .WithDocument(OneSpanSign.Sdk.Builder.DocumentBuilder.NewDocumentNamed("Test Document")
                    .WithId(documentId)
                    .WithData(new Dictionary<string, object> { { "customerId", "12345" } }))
                .Build();
            package.Id = new PackageId(PackageUid);

            clientMock.Setup(c => c.Put(metadataPath, It.IsAny<string>())).Returns((string)null);

            packageService.ForceUpdateDocumentMetadata(package, package.GetDocument("Test Document"));

            // Body is the bare data map, not a serialized Document; a single PUT (no contract-resolver retry).
            clientMock.Verify(c => c.Put(metadataPath, "{\"customerId\":\"12345\"}"), Times.Once);
            clientMock.Verify(c => c.Put(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void ForceUpdateDocumentMetadataWhenServerErrorThrowsOssServerException()
        {
            const string documentId = "doc1";
            var metadataPath = BuildDocumentMetadataPath(PackageUid, documentId);

            var package = OneSpanSign.Sdk.Builder.PackageBuilder.NewPackageNamed("Test Package")
                .WithDocument(OneSpanSign.Sdk.Builder.DocumentBuilder.NewDocumentNamed("Test Document")
                    .WithId(documentId)
                    .WithData(new Dictionary<string, object>()))
                .Build();
            package.Id = new PackageId(PackageUid);

            var serverError = new ServerError { Code = 400, Message = "validation error" };
            clientMock.Setup(c => c.Put(metadataPath, It.IsAny<string>()))
                .Throws(new OssServerException("server error", serverError, null));

            Assert.Throws<OssServerException>(() =>
                packageService.ForceUpdateDocumentMetadata(package, package.GetDocument("Test Document")));
        }

        [Test]
        public void ForceUpdatePackageMetadataPutsBareDataMapToMetadataEndpoint()
        {
            var metadataPath = BuildPackageMetadataPath(PackageUid);

            var package = OneSpanSign.Sdk.Builder.PackageBuilder.NewPackageNamed("Test Package")
                .WithAttributes(new DocumentPackageAttributes(new Dictionary<string, object> { { "customerId", "12345" } }))
                .Build();
            package.Id = new PackageId(PackageUid);

            clientMock.Setup(c => c.Put(metadataPath, It.IsAny<string>())).Returns((string)null);

            packageService.ForceUpdatePackageMetadata(package);

            // Body is the bare attributes map, not a serialized Package; a single PUT.
            clientMock.Verify(c => c.Put(metadataPath, "{\"customerId\":\"12345\"}"), Times.Once);
            clientMock.Verify(c => c.Put(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void ForceUpdatePackageMetadataWhenServerErrorThrowsOssServerException()
        {
            var metadataPath = BuildPackageMetadataPath(PackageUid);

            var package = OneSpanSign.Sdk.Builder.PackageBuilder.NewPackageNamed("Test Package")
                .WithAttributes(new DocumentPackageAttributes())
                .Build();
            package.Id = new PackageId(PackageUid);

            var serverError = new ServerError { Code = 400, Message = "validation error" };
            clientMock.Setup(c => c.Put(metadataPath, It.IsAny<string>()))
                .Throws(new OssServerException("server error", serverError, null));

            Assert.Throws<OssServerException>(() =>
                packageService.ForceUpdatePackageMetadata(package));
        }

        [Test]
        public void ForceUpdateRoleMetadataPutsBareDataMapToMetadataEndpoint()
        {
            const string roleId = "role1";
            var metadataPath = BuildRoleMetadataPath(PackageUid, roleId);

            var signer = OneSpanSign.Sdk.Builder.SignerBuilder.NewSignerWithEmail("john@example.com")
                .WithFirstName("John")
                .WithLastName("Smith")
                .Build();
            signer.Id = roleId;
            signer.Data = new Dictionary<string, object> { { "customerId", "12345" } };

            var package = OneSpanSign.Sdk.Builder.PackageBuilder.NewPackageNamed("Test Package").Build();
            package.Id = new PackageId(PackageUid);

            clientMock.Setup(c => c.Put(metadataPath, It.IsAny<string>())).Returns((string)null);

            packageService.ForceUpdateRoleMetadata(package, signer);

            // Body is the bare data map, not a serialized Role; a single PUT.
            clientMock.Verify(c => c.Put(metadataPath, "{\"customerId\":\"12345\"}"), Times.Once);
            clientMock.Verify(c => c.Put(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void ForceUpdateRoleMetadataWhenServerErrorThrowsOssServerException()
        {
            const string roleId = "role1";
            var metadataPath = BuildRoleMetadataPath(PackageUid, roleId);

            var signer = OneSpanSign.Sdk.Builder.SignerBuilder.NewSignerWithEmail("john@example.com")
                .WithFirstName("John")
                .WithLastName("Smith")
                .Build();
            signer.Id = roleId;
            signer.Data = new Dictionary<string, object>();

            var package = OneSpanSign.Sdk.Builder.PackageBuilder.NewPackageNamed("Test Package").Build();
            package.Id = new PackageId(PackageUid);

            var serverError = new ServerError { Code = 400, Message = "validation error" };
            clientMock.Setup(c => c.Put(metadataPath, It.IsAny<string>()))
                .Throws(new OssServerException("server error", serverError, null));

            Assert.Throws<OssServerException>(() =>
                packageService.ForceUpdateRoleMetadata(package, signer));
        }

        [Test]
        public void GetPackageMetadataReadsDataMapFromMetadataEndpoint()
        {
            clientMock.Setup(c => c.Get(BuildPackageMetadataPath(PackageUid))).Returns("{\"customerId\":\"12345\"}");

            var metadata = packageService.GetPackageMetadata(new PackageId(PackageUid));

            Assert.AreEqual(1, metadata.Count);
            Assert.AreEqual("12345", metadata["customerId"]);
        }

        [Test]
        public void GetDocumentMetadataReadsDataMapFromMetadataEndpoint()
        {
            clientMock.Setup(c => c.Get(BuildDocumentMetadataPath(PackageUid, "doc1"))).Returns("{\"region\":\"EMEA\"}");

            var metadata = packageService.GetDocumentMetadata(new PackageId(PackageUid), "doc1");

            Assert.AreEqual(1, metadata.Count);
            Assert.AreEqual("EMEA", metadata["region"]);
        }

        [Test]
        public void GetRoleMetadataReadsDataMapFromMetadataEndpoint()
        {
            clientMock.Setup(c => c.Get(BuildRoleMetadataPath(PackageUid, "role1"))).Returns("{}");

            var metadata = packageService.GetRoleMetadata(new PackageId(PackageUid), "role1");

            Assert.IsEmpty(metadata);
        }

        [Test]
        public void GetRoleMetadataWhenServerErrorThrowsOssServerException()
        {
            var serverError = new ServerError { Code = 404, Message = "not found" };
            clientMock.Setup(c => c.Get(BuildRoleMetadataPath(PackageUid, "role1")))
                .Throws(new OssServerException("server error", serverError, null));

            Assert.Throws<OssServerException>(() =>
                packageService.GetRoleMetadata(new PackageId(PackageUid), "role1"));
        }

        private static string BuildPackageMetadataPath(string packageUid) =>
            new UrlTemplate(BaseUrl).UrlFor(UrlTemplate.PACKAGE_METADATA_PATH)
                .Replace("{packageId}", packageUid).Build();

        [Test]
        public void GetFieldOverlapsParsesOverlapsFromValidateEndpoint()
        {
            var overlapsPath = new UrlTemplate(BaseUrl).UrlFor(UrlTemplate.FIELD_OVERLAPS_PATH)
                .Replace("{packageId}", PackageUid).Build();
            const string response = "{\"overlaps\":[{"
                + "\"field\":{\"id\":\"checkbox1\",\"name\":\"Agree\",\"documentId\":\"doc1\",\"page\":0,\"signerId\":\"signer1\"},"
                + "\"conflictsWith\":["
                + "{\"field\":{\"id\":\"checkbox2\",\"name\":\"Disagree\"},\"overlapType\":\"CLICKABLE_AREA_VS_CLICKABLE_AREA\"},"
                + "{\"field\":{\"id\":\"signature1\",\"name\":\"\"},\"overlapType\":\"CLICKABLE_AREA_VS_FIELD\"}"
                + "]}]}";
            clientMock.Setup(c => c.Get(overlapsPath)).Returns(response);

            var result = packageService.GetFieldOverlaps(new PackageId(PackageUid));

            Assert.IsTrue(result.HasOverlaps);
            Assert.AreEqual(1, result.Overlaps.Count);

            var overlap = result.Overlaps[0];
            Assert.AreEqual("checkbox1", overlap.Field.Id);
            Assert.AreEqual("Agree", overlap.Field.Name);
            Assert.AreEqual("doc1", overlap.Field.DocumentId);
            Assert.AreEqual(0, overlap.Field.Page);
            Assert.AreEqual("signer1", overlap.Field.SignerId);

            Assert.AreEqual(2, overlap.ConflictsWith.Count);
            Assert.AreEqual("checkbox2", overlap.ConflictsWith[0].Field.Id);
            Assert.AreEqual("Disagree", overlap.ConflictsWith[0].Field.Name);
            Assert.AreEqual(OverlapType.CLICKABLE_AREA_VS_CLICKABLE_AREA, overlap.ConflictsWith[0].OverlapType);
            Assert.AreEqual("signature1", overlap.ConflictsWith[1].Field.Id);
            Assert.AreEqual("", overlap.ConflictsWith[1].Field.Name);
            Assert.AreEqual(OverlapType.CLICKABLE_AREA_VS_FIELD, overlap.ConflictsWith[1].OverlapType);
        }

        [Test]
        public void GetFieldOverlapsReturnsEmptyResultWhenNoOverlaps()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"overlaps\":[]}");

            var result = packageService.GetFieldOverlaps(new PackageId(PackageUid));

            Assert.IsFalse(result.HasOverlaps);
            Assert.AreEqual(0, result.Overlaps.Count);
        }

        [Test]
        public void GetPackageWithNullOrEmptyOptionsSendsNoQueryString()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns(PackageJsonWithDue("pkg1", "2026-10-10T15:58:47Z"));

            packageService.GetPackageWithOptions(new PackageId("pkg1"), null);
            packageService.GetPackageWithOptions(new PackageId("pkg1"), PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().Build());

            clientMock.Verify(c => c.Get("http://baseurl/packages/pkg1"), Times.Exactly(2));
        }

        [Test]
        public void GetPackageWithTransactionTimezoneReturnsExpiryDateWithOffset()
        {
            clientMock.Setup(c => c.Get("http://baseurl/packages/pkg1?useTransactionTimezone=true"))
                .Returns(PackageJsonWithDue("pkg1", "2026-10-10T19:28:47+03:30"));

            DocumentPackage documentPackage = packageService.GetPackageWithOptions(new PackageId("pkg1"),
                PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().WithTransactionTimezone().Build());

            Assert.AreEqual(new DateTimeOffset(2026, 10, 10, 19, 28, 47, new TimeSpan(3, 30, 0)), documentPackage.ExpiryDateWithOffset);
            Assert.AreEqual(new TimeSpan(3, 30, 0), documentPackage.ExpiryDateWithOffset.Value.Offset);
            Assert.AreEqual(new DateTime(2026, 10, 10, 15, 58, 47, DateTimeKind.Utc), documentPackage.ExpiryDate.Value.ToUniversalTime());
        }

        [Test]
        public void GetPackageWithoutTransactionTimezoneKeepsUtcExpiryDate()
        {
            clientMock.Setup(c => c.Get("http://baseurl/packages/pkg1")).Returns(PackageJsonWithDue("pkg1", "2026-10-10T15:58:47Z"));

            DocumentPackage documentPackage = packageService.GetPackageWithOptions(new PackageId("pkg1"), null);

            Assert.IsNull(documentPackage.ExpiryDateWithOffset);
            Assert.AreEqual(new DateTime(2026, 10, 10, 15, 58, 47, DateTimeKind.Utc), documentPackage.ExpiryDate.Value.ToUniversalTime());
        }

        [Test]
        public void GetPackageSendsOnlyTheOptionsThatAreSet()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns(PackageJsonWithDue("pkg1", "2026-10-10T15:58:47Z"));

            packageService.GetPackageWithOptions(new PackageId("pkg1"), PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions()
                .WithTransactionTimezone()
                .WithExtensions(DocumentPackageRequestExtension.ALERTS)
                .Build());

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages/pkg1?extensions=ALERTS&useTransactionTimezone=true");
        }

        [Test]
        public void GetPackageSendsRawSignatureCapture()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns(PackageJsonWithDue("pkg1", "2026-10-10T15:58:47Z"));

            packageService.GetPackageWithOptions(new PackageId("pkg1"),
                PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().WithRawSignatureCapture().Build());

            clientMock.Verify(c => c.Get("http://baseurl/packages/pkg1?rawSignatureCapture=true"));
        }

        [Test]
        public void GetPackageWithOptionsSendsExtensionsAsDeprecatedGetPackage()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns(PackageJsonWithDue("pkg1", "2026-10-10T15:58:47Z"));

            packageService.GetPackage(new PackageId("pkg1"),
                new HashSet<DocumentPackageRequestExtension> { DocumentPackageRequestExtension.ALERTS });
            packageService.GetPackageWithOptions(new PackageId("pkg1"),
                PackageRetrievalOptionsBuilder.NewPackageRetrievalOptions().WithExtensions(DocumentPackageRequestExtension.ALERTS).Build());

            clientMock.Verify(c => c.Get("http://baseurl/packages/pkg1?extensions=ALERTS"), Times.Exactly(2));
        }

        [Test]
        public void GetPackagesSendsPageBoundsAndConvertsValues()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>()))
                .Returns("{\"results\":[" + PackageJsonWithDue("pkg1", "2026-10-10T19:28:47+03:30") + "],\"count\":1}");
            PackageListOptions options = PackageListOptionsBuilder.NewPackageListOptions()
                .WithStatus(DocumentPackageStatus.SENT)
                .WithDateRange(new DateTime(2026, 10, 1, 10, 0, 0, DateTimeKind.Utc), null)
                .WithTransactionTimezone()
                .Build();

            Page<DocumentPackage> page = packageService.GetPackagesWithOptions(new PageRequest(1, 5), options);

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages?from=1&to=5&query=SENT"
                + "&startDate=2026-10-01T10%3A00%3A00Z&useTransactionTimezone=true");
            DocumentPackage listed = null;
            foreach (DocumentPackage documentPackage in page)
            {
                listed = documentPackage;
            }
            Assert.AreEqual(new TimeSpan(3, 30, 0), listed.ExpiryDateWithOffset.Value.Offset);
        }

        [Test]
        public void GetPackagesWithNullOrEmptyOptionsSendsOnlyPageBounds()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetPackagesWithOptions(new PageRequest(1, 5), null);
            packageService.GetPackagesWithOptions(new PageRequest(1, 5), PackageListOptionsBuilder.NewPackageListOptions().Build());

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages?from=1&to=5", 2);
        }

        [Test]
        public void GetPackagesSendsTemplateTypeAndVisibility()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetPackagesWithOptions(new PageRequest(1, 5),
                PackageListOptionsBuilder.NewPackageListOptions().ForTemplates().WithVisibility(Visibility.ACCOUNT).Build());

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages?from=1&to=5&type=template&visibility=ACCOUNT");
        }

        [Test]
        public void GetPackagesSendsOnlyEndDateForOpenStartRange()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");
            PackageListOptions options = PackageListOptionsBuilder.NewPackageListOptions()
                .WithDateRange(null, new DateTime(2026, 10, 2, 10, 0, 0, DateTimeKind.Utc))
                .Build();

            packageService.GetPackagesWithOptions(new PageRequest(1, 5), options);

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages?from=1&to=5&endDate=2026-10-02T10%3A00%3A00Z");
        }

        [Test]
        public void GetPackagesUrlEncodesStatus()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetPackagesWithOptions(new PageRequest(1, 5),
                PackageListOptionsBuilder.NewPackageListOptions().WithStatus("a&b").Build());

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages?from=1&to=5&query=a%26b");
        }

        [Test]
        public void GetPackagesKeepsCauseWhenResponseCannotBeRead()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("not json");

            OssException e = Assert.Throws<OssException>(() => packageService.GetPackagesWithOptions(new PageRequest(1, 5), null));

            Assert.IsNotNull(e.InnerException);
        }

#pragma warning disable 618
        [Test]
        public void DeprecatedGetPackagesStillSendsSameUrl()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetPackages(DocumentPackageStatus.SENT, new PageRequest(1, 5));

            clientMock.Verify(c => c.Get("http://baseurl/packages?query=SENT&from=1&to=5"));
        }

        [Test]
        public void GetPackagesWithOptionsSendsSameStatusAsDeprecatedGetPackages()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetPackagesWithOptions(new PageRequest(1, 5),
                PackageListOptionsBuilder.NewPackageListOptions().WithStatus(DocumentPackageStatus.SENT).Build());

            VerifyGetUrlIgnoringParamOrder("http://baseurl/packages?query=SENT&from=1&to=5");
        }

        [Test]
        public void DeprecatedGetTemplatesStillSendsSameParams()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetTemplates(new PageRequest(1, 5), Visibility.SENDER);
            packageService.GetTemplates(new PageRequest(1, 5));

            clientMock.Verify(c => c.Get("http://baseurl/packages?type=template&from=1&to=5&visibility=SENDER"));
            clientMock.Verify(c => c.Get("http://baseurl/packages?type=template&from=1&to=5"));
        }

        [Test]
        public void DeprecatedGetUpdatedPackagesWithinDateRangeStillSendsSameUrl()
        {
            clientMock.Setup(c => c.Get(It.IsAny<string>())).Returns("{\"results\":[],\"count\":0}");

            packageService.GetUpdatedPackagesWithinDateRange(DocumentPackageStatus.SENT, new PageRequest(1, 5),
                new DateTime(2026, 10, 1, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 2, 10, 0, 0, DateTimeKind.Utc));

            clientMock.Verify(c => c.Get("http://baseurl/packages?query=SENT&from=1&to=5"
                + "&startDate=2026-10-01T10:00:00Z&endDate=2026-10-02T10:00:00Z"));
        }
#pragma warning restore 618

        [Test]
        public void PackageDeserializationKeepsDueOffset()
        {
            Package apiPackage = JsonConvert.DeserializeObject<Package>(PackageJsonWithDue("pkg1", "2026-10-10T19:28:47+03:30"), OssClientSettings());

            Assert.AreEqual(new DateTime(2026, 10, 10, 15, 58, 47, DateTimeKind.Utc), apiPackage.Due);
            Assert.AreEqual(DateTimeKind.Utc, apiPackage.Due.Value.Kind);
            Assert.AreEqual(new TimeSpan(3, 30, 0), apiPackage.DueWithOffset.Value.Offset);
        }

        [Test]
        public void PackageDeserializationOfUtcDueHasNoOffset()
        {
            Package apiPackage = JsonConvert.DeserializeObject<Package>(PackageJsonWithDue("pkg1", "2026-10-10T15:58:47Z"), OssClientSettings());

            Assert.AreEqual(new DateTime(2026, 10, 10, 15, 58, 47, DateTimeKind.Utc), apiPackage.Due);
            Assert.IsNull(apiPackage.DueWithOffset);
        }

        [Test]
        public void PackageDeserializationWithoutDueLeavesItNull()
        {
            Package apiPackage = JsonConvert.DeserializeObject<Package>("{\"id\":\"pkg1\",\"due\":null}", OssClientSettings());

            Assert.IsNull(apiPackage.Due);
            Assert.IsNull(apiPackage.DueWithOffset);
        }

        [Test]
        public void PackageSerializationKeepsDueInUtc()
        {
            Package apiPackage = JsonConvert.DeserializeObject<Package>(PackageJsonWithDue("pkg1", "2026-10-10T19:28:47+03:30"), OssClientSettings());

            StringAssert.Contains("\"due\":\"2026-10-10T15:58:47Z\"", JsonConvert.SerializeObject(apiPackage, OssClientSettings()));
        }

        [Test]
        public void PackageSerializationWritesDueAsBefore()
        {
            DateTime due = new DateTime(2026, 10, 10, 15, 58, 47, 123, DateTimeKind.Local);
            Package apiPackage = new Package { Id = "pkg1", Due = due };

            string json = JsonConvert.SerializeObject(apiPackage, OssClientSettings());

            // The same value the serializer wrote when "due" was bound to the DateTime property
            string expected = JsonConvert.SerializeObject(new { due = (DateTime?) due }, OssClientSettings());
            StringAssert.Contains(expected.Trim('{', '}'), json);
        }

        [Test]
        public void PackageSerializationOmitsNullDue()
        {
            StringAssert.DoesNotContain("\"due\"", JsonConvert.SerializeObject(new Package { Id = "pkg1" }, OssClientSettings()));
        }

        [Test]
        public void SetDueClearsOffsetFromServer()
        {
            Package apiPackage = JsonConvert.DeserializeObject<Package>(PackageJsonWithDue("pkg1", "2026-10-10T19:28:47+03:30"), OssClientSettings());

            apiPackage.Due = DateTime.UtcNow;

            Assert.IsNull(apiPackage.DueWithOffset);
        }

        private void VerifyGetUrlIgnoringParamOrder(string expectedUrl, int wantedNumberOfCalls = 1)
        {
            var urls = new List<string>();
            clientMock.Verify(c => c.Get(Capture.In(urls)), Times.Exactly(wantedNumberOfCalls));
            foreach (string actualUrl in urls)
            {
                Assert.AreEqual(WithSortedParams(expectedUrl), WithSortedParams(actualUrl));
            }
        }

        private static string WithSortedParams(string url)
        {
            string[] pathAndQuery = url.Split(new[] { '?' }, 2);
            if (pathAndQuery.Length == 1)
            {
                return url;
            }
            string[] parameters = pathAndQuery[1].Split('&');
            Array.Sort(parameters, StringComparer.Ordinal);
            return pathAndQuery[0] + "?" + string.Join("&", parameters);
        }

        private static string PackageJsonWithDue(string packageUid, string due) =>
            "{\"id\":\"" + packageUid + "\",\"name\":\"Test Package\",\"autocomplete\":true,\"status\":\"DRAFT\",\"due\":\"" + due
            + "\",\"timezoneId\":\"Asia/Tehran\"}";

        // The settings OssClient uses
        private static JsonSerializerSettings OssClientSettings() =>
            new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                DateTimeZoneHandling = DateTimeZoneHandling.Utc
            };

        private static string BuildRoleMetadataPath(string packageUid, string roleId) =>
            new UrlTemplate(BaseUrl).UrlFor(UrlTemplate.ROLE_METADATA_PATH)
                .Replace("{packageId}", packageUid)
                .Replace("{roleId}", roleId).Build();

        private static string BuildDocumentMetadataPath(string packageUid, string documentId) =>
            new UrlTemplate(BaseUrl).UrlFor(UrlTemplate.DOCUMENT_METADATA_PATH)
                .Replace("{packageId}", packageUid)
                .Replace("{documentId}", documentId).Build();

        private static string BuildPackagePath(string uid) =>
            new UrlTemplate(BaseUrl).UrlFor(UrlTemplate.PACKAGE_ID_PATH)
                .Replace("{packageId}", uid).Build();

        private static string BuildLocalizeConsentPath(string uid) =>
            new UrlTemplate(BaseUrl).UrlFor(UrlTemplate.LOCALIZE_CONSENT_PATH)
                .Replace("{packageId}", uid).Build();

        private static Package ApiPackage(string uid, string language) =>
            new Package { Id = uid, Language = language };

        private static Package ApiPackageWithDefaultConsent(string uid, string language, bool isAccepted)
        {
            var package = ApiPackage(uid, language);
            var doc = new OneSpanSign.API.Document { Id = DocumentAcceptanceUtil.DEFAULT_CONSENT_ID };
            if (isAccepted)
            {
                doc.Data = new Dictionary<string, object>
                {
                    { DocumentAcceptanceUtil.DOC_DATA_ACCEPTED_BY_SIGNERS, "56320d1e-4c71-4b6e-86f4-0d5c7d07d069" }
                };
            }
            package.AddDocument(doc);
            return package;
        }

        private static ConsentLocalizationData CreateConsentLocalizationData(string uid, string language) =>
            new ConsentLocalizationData
            {
                ConsentId = "default-consent",
                ConsentMetadata = new ConsentLocalizationData.ConsentMetadataDetails
                {
                    PackageInfo = new ConsentLocalizationData.PackageInfo { Uid = uid, Language = language },
                    Properties = new ConsentLocalizationData.ResourceMetadata { AccountId = "sample-account-id", Language = language },
                    Document = new ConsentLocalizationData.ResourceMetadata { AccountId = "sample-account-id", Language = language }
                }
            };

        private static string ToJson(object obj) => JsonConvert.SerializeObject(obj);
    }
}
