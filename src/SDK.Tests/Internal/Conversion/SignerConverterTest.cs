using NUnit.Framework;
using System;
using System.Collections.Generic;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;
using NotificationMethod = OneSpanSign.API.NotificationMethod;

namespace SDK.Tests
{
    [TestFixture()]
    public class SignerConverterTest
    {
		private OneSpanSign.Sdk.Signer sdkSigner1 = null;
		private OneSpanSign.API.Signer apiSigner1 = null;
		private OneSpanSign.API.Role apiRole = null;
		private SignerConverter converter = null;

		[Test()]
		public void ConvertAPIToAPI()
		{
			apiRole = CreateTypicalAPIRole();
			apiSigner1 = new SignerConverter(apiRole).ToAPISigner();

			Assert.IsNotNull(apiSigner1);
			Assert.AreEqual(apiSigner1, apiRole.Signers[0]);
		}

		[Test()]
		public void ConvertNullAPIToAPI()
		{
			apiRole = null;
			converter = new SignerConverter(apiRole);

			Assert.IsNull(converter.ToAPISigner());
		}

		[Test()]
		public void ConvertNullSDKToAPI()
		{
			sdkSigner1 = null;
			converter = new SignerConverter(sdkSigner1);

			Assert.IsNull(converter.ToAPISigner());
		}

		[Test()]
		public void ConvertSDKToAPI()
		{
			sdkSigner1 = CreateTypicalSDKSigner();
			apiSigner1 = new SignerConverter(sdkSigner1).ToAPISigner();

			Assert.IsNotNull(apiSigner1);
			Assert.AreEqual(apiSigner1.Email, sdkSigner1.Email);
			Assert.AreEqual(apiSigner1.FirstName, sdkSigner1.FirstName);
			Assert.AreEqual(apiSigner1.LastName, sdkSigner1.LastName);
            Assert.AreEqual(apiSigner1.Company, sdkSigner1.Company);
            Assert.AreEqual(apiSigner1.Language, sdkSigner1.Language);
			Assert.AreEqual(apiSigner1.Title, sdkSigner1.Title);
			Assert.AreEqual(apiSigner1.NotificationMethods.Primary, NotificationMethodsConverter.ConvertNotificationMethodsToAPI(sdkSigner1.NotificationMethods.Primary));
			Assert.AreEqual(apiSigner1.Phone, sdkSigner1.NotificationMethods.Phone);
		}

		[Test()]
		public void ConvertSDKSignerToAPIRole()
		{
			sdkSigner1 = CreateTypicalSDKSigner();
			String roleId = System.Guid.NewGuid().ToString().Replace("-", "");
			apiRole = new SignerConverter(sdkSigner1).ToAPIRole(roleId);

			Assert.IsNotNull(apiRole);
			Assert.AreEqual(apiRole.Signers[0].Email, sdkSigner1.Email);
			Assert.AreEqual(apiRole.Signers[0].FirstName, sdkSigner1.FirstName);
			Assert.AreEqual(apiRole.Signers[0].LastName, sdkSigner1.LastName);
            Assert.AreEqual(apiRole.Signers[0].Company, sdkSigner1.Company);
            Assert.AreEqual(apiRole.Signers[0].Language, sdkSigner1.Language);
			Assert.AreEqual(apiRole.Signers[0].Title, sdkSigner1.Title);
			Assert.AreEqual(apiRole.Signers[0].NotificationMethods.Primary, NotificationMethodsConverter.ConvertNotificationMethodsToAPI(sdkSigner1.NotificationMethods.Primary));
			Assert.AreEqual(apiRole.Signers[0].Phone, sdkSigner1.NotificationMethods.Phone);

			Assert.AreEqual(apiRole.Id, sdkSigner1.Id);
			Assert.AreEqual(apiRole.Name, sdkSigner1.Id);
			Assert.AreEqual(apiRole.EmailMessage.Content, sdkSigner1.Message);

			string attachmentName = apiRole.AttachmentRequirements[0].Name;
			Assert.AreEqual(apiRole.AttachmentRequirements[0].Name, sdkSigner1.GetAttachmentRequirement(attachmentName).Name);
			Assert.AreEqual(apiRole.AttachmentRequirements[0].Description, sdkSigner1.GetAttachmentRequirement(attachmentName).Description);
			Assert.AreEqual(apiRole.AttachmentRequirements[0].Required, sdkSigner1.GetAttachmentRequirement(attachmentName).Required);
		}

        [Test()]
		public void ConvertSDKSignerWithNullEntriesToAPIRole()
        {
			String roleId = System.Guid.NewGuid().ToString().Replace("-", "");
			sdkSigner1 = SignerBuilder.NewSignerWithEmail("abc@test.com")
				.CanChangeSigner()
				.DeliverSignedDocumentsByEmail()
				.SigningOrder(1)
                .WithCompany("ABC Inc.")
                .WithLanguage("fr")
				.WithFirstName("first name")
				.WithLastName("last name")
				.WithTitle("Miss")
				.Build();

			apiRole = new SignerConverter(sdkSigner1).ToAPIRole(roleId);

			Assert.IsNotNull(apiRole);
			Assert.AreEqual(apiRole.Signers[0].Email, sdkSigner1.Email);
			Assert.AreEqual(apiRole.Signers[0].FirstName, sdkSigner1.FirstName);
			Assert.AreEqual(apiRole.Signers[0].LastName, sdkSigner1.LastName);
            Assert.AreEqual(apiRole.Signers[0].Company, sdkSigner1.Company);
            Assert.AreEqual(apiRole.Signers[0].Language, sdkSigner1.Language);
			Assert.AreEqual(apiRole.Signers[0].Title, sdkSigner1.Title);
			Assert.IsNull(apiRole.Signers[0].NotificationMethods);
			Assert.AreEqual(apiRole.Id, roleId);
			Assert.AreEqual(apiRole.Name, roleId);
			Assert.IsNull(apiRole.EmailMessage);
        }

        [Test()]
        public void ConvertAPIToSDK()
        {
            apiRole = CreateTypicalAPIRole();
            apiSigner1 = apiRole.Signers[0];

            sdkSigner1 = new SignerConverter(apiRole).ToSDKSigner();

            Assert.IsNotNull(sdkSigner1);
            Assert.AreEqual(apiSigner1.Email, sdkSigner1.Email);
            Assert.AreEqual(apiSigner1.FirstName, sdkSigner1.FirstName);
            Assert.AreEqual(apiSigner1.LastName, sdkSigner1.LastName);
            Assert.AreEqual(apiSigner1.Company, sdkSigner1.Company);
            Assert.AreEqual(apiSigner1.SignerType, sdkSigner1.SignerType);
            Assert.AreEqual(apiSigner1.Title, sdkSigner1.Title);
            Assert.AreEqual(apiSigner1.Language, sdkSigner1.Language);
            Assert.AreEqual(apiRole.Id, sdkSigner1.Id);
            Assert.AreEqual(apiRole.Index, sdkSigner1.SigningOrder);
            Assert.AreEqual(apiRole.Reassign, sdkSigner1.CanChangeSigner);
            Assert.AreEqual(apiRole.EmailMessage.Content, sdkSigner1.Message);
            Assert.AreEqual(apiSigner1.Delivery.Email, sdkSigner1.DeliverSignedDocumentsByEmail);
            Assert.AreEqual(apiSigner1.NotificationMethods.Primary, NotificationMethodsConverter.ConvertNotificationMethodsToAPI(sdkSigner1.NotificationMethods.Primary));


            string attachmentName = apiRole.AttachmentRequirements[0].Name;
            OneSpanSign.API.AttachmentRequirement apiAttachment = apiRole.AttachmentRequirements[0];
            OneSpanSign.Sdk.AttachmentRequirement sdkAttachment = sdkSigner1.GetAttachmentRequirement(attachmentName);
            Assert.AreEqual(attachmentName, sdkSigner1.GetAttachmentRequirement(attachmentName).Name);
            Assert.AreEqual(apiAttachment.Description, sdkAttachment.Description);
            Assert.AreEqual(apiAttachment.Required, sdkAttachment.Required);
            Assert.AreEqual(apiAttachment.Status.ToString(), sdkAttachment.Status.ToString());
            Assert.AreEqual(apiAttachment.Comment, sdkAttachment.SenderComment);
        }

		[Test()]
		public void ConvertCarbonCopyRecipientFromAPIToSDK()
		{
			apiRole = CreateTypicalAPIRole();
			apiRole.Type = OneSpanSign.API.Role.TYPE_CARBON_COPY_RECIPIENT;

			sdkSigner1 = new SignerConverter(apiRole).ToSDKSigner();

			Assert.IsTrue(sdkSigner1.CarbonCopyRecipient);
		}

		[Test()]
		public void ConvertNonCarbonCopyRecipientFromAPIToSDK()
		{
			apiRole = CreateTypicalAPIRole();

			sdkSigner1 = new SignerConverter(apiRole).ToSDKSigner();

			Assert.IsFalse(sdkSigner1.CarbonCopyRecipient);
		}

		[Test()]
		public void ConvertCarbonCopyRecipientFromSDKToAPIRole()
		{
			sdkSigner1 = CreateCarbonCopyRecipient();
			String roleId = System.Guid.NewGuid().ToString().Replace("-", "");

			apiRole = new SignerConverter(sdkSigner1).ToAPIRole(roleId);

			Assert.AreEqual(OneSpanSign.API.Role.TYPE_CARBON_COPY_RECIPIENT, apiRole.Type);
			Assert.AreEqual(1, apiRole.Signers.Count);
		}

		[Test()]
		public void ConvertCarbonCopyRecipientFromSDKToAPIRoleWithIdAndName()
		{
			sdkSigner1 = CreateCarbonCopyRecipient();
			String roleId = System.Guid.NewGuid().ToString().Replace("-", "");

			apiRole = new SignerConverter(sdkSigner1).ToAPIRole(roleId, "Carbon copy recipient");

			Assert.AreEqual(OneSpanSign.API.Role.TYPE_CARBON_COPY_RECIPIENT, apiRole.Type);
		}

		[Test()]
		public void ConvertNonCarbonCopyRecipientFromSDKToAPIRoleLeavesTypeUnset()
		{
			sdkSigner1 = SignerBuilder.NewSignerWithEmail("abc@test.com")
				.WithFirstName("first name")
				.WithLastName("last name")
				.Build();
			String roleId = System.Guid.NewGuid().ToString().Replace("-", "");

			apiRole = new SignerConverter(sdkSigner1).ToAPIRole(roleId);

			Assert.IsNull(apiRole.Type);
		}

		/// <summary>
		/// A carbon copy recipient round-tripped through the API must still be a carbon copy recipient,
		/// otherwise a get-then-update cycle silently downgrades it to a regular signer.
		/// </summary>
		[Test()]
		public void CarbonCopyRecipientSurvivesRoundTrip()
		{
			String roleId = System.Guid.NewGuid().ToString().Replace("-", "");
			apiRole = new SignerConverter(CreateCarbonCopyRecipient()).ToAPIRole(roleId);

			sdkSigner1 = new SignerConverter(apiRole).ToSDKSigner();

			Assert.IsTrue(sdkSigner1.CarbonCopyRecipient);
		}

		private OneSpanSign.Sdk.Signer CreateCarbonCopyRecipient()
		{
			return SignerBuilder.NewSignerWithEmail("carboncopy@test.com")
				.WithFirstName("first name")
				.WithLastName("last name")
				.AsCarbonCopyRecipient()
				.Build();
		}

		private OneSpanSign.Sdk.Signer CreateTypicalSDKSigner()
		{
            return SignerBuilder.NewSignerWithEmail("abc@test.com")
				.CanChangeSigner()
				.DeliverSignedDocumentsByEmail()
				.SigningOrder(1)
                .WithCompany("ABC Inc")
                .WithLanguage("fr")
				.WithCustomId("1")
				.WithFirstName("first name")
				.WithLastName("last name")
				.WithEmailMessage("Email message")
				.WithTitle("Miss")
				.WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName("driver's license")
					.WithDescription("Please upload your scanned driver's license")
					.IsRequiredAttachment()
					.Build())
				.WithNotificationMethods(NotificationMethodsBuilder.NewNotificationMethods()
					.WithPhoneNumber("+15437567483")
					.WithPrimaryMethods(OneSpanSign.Sdk.NotificationMethod.EMAIL, OneSpanSign.Sdk.NotificationMethod.SMS)
					)
				.Build();
		}

		private OneSpanSign.API.Role CreateTypicalAPIRole()
		{
			OneSpanSign.API.Role apiRole = new OneSpanSign.API.Role();

            OneSpanSign.API.Signer apiSigner = new OneSpanSign.API.Signer();
            apiSigner.Email = "test@abc.com";
            apiSigner.FirstName = "Signer first name";
            apiSigner.LastName = "Signer last name";
            apiSigner.Company = "ABC Inc.";
            apiSigner.SignerType = "THIRD_PARTY_SIGNER";
            apiSigner.Language = "fr";
            apiSigner.Title = "Doctor";

            OneSpanSign.API.Delivery delivery = new OneSpanSign.API.Delivery();
            delivery.Download = true;
            delivery.Email = true;

            apiSigner.Delivery = delivery;
            apiSigner.Id = "1";
            apiSigner.Phone = "+15437567483";
            apiSigner.NotificationMethods = new OneSpanSign.API.NotificationMethods(new HashSet<NotificationMethod> { NotificationMethod.EMAIL, NotificationMethod.SMS });   
			apiRole.AddSigner(apiSigner);
			apiRole.Id = "3";
			apiRole.Name = "Signer name";
			apiRole.Index = 0;
			apiRole.Reassign = true;
			OneSpanSign.API.BaseMessage baseMessage = new OneSpanSign.API.BaseMessage();
			baseMessage.Content = "Base message content.";
			apiRole.EmailMessage = baseMessage;
			apiRole.Locked = true;

			OneSpanSign.API.AttachmentRequirement attachmentRequirement = new OneSpanSign.API.AttachmentRequirement();
			attachmentRequirement.Name = "Driver's license";
			attachmentRequirement.Description = "Please upload your scanned driver's license.";
            attachmentRequirement.Status = OneSpanSign.Sdk.RequirementStatus.INCOMPLETE.getApiValue();
			attachmentRequirement.Required = true;
			attachmentRequirement.Comment = "Attachment was not uploaded";
			apiRole.AddAttachmentRequirement(attachmentRequirement);

			return apiRole;
		}

		// The backend returns "email": "" when the optionalSignerEmail account feature is ON.
		[Test()]
		public void ConvertAPIRoleWithEmptyEmailToSDK()
		{
			apiRole = DeserializeRole(SignerRoleJsonWithoutEmail("{\"primary\":[\"EMAIL\"]}"));

			sdkSigner1 = new SignerConverter(apiRole).ToSDKSigner();

			Assert.IsNotNull(sdkSigner1, "Signer was not read");
			Assert.AreEqual("", sdkSigner1.Email, "Email was not read as empty");
			Assert.AreEqual("John", sdkSigner1.FirstName, "First name was not correctly set");
			Assert.AreEqual("Smith", sdkSigner1.LastName, "Last name was not correctly set");
			Assert.AreEqual("Acme Inc.", sdkSigner1.Company, "Company was not correctly set");
			Assert.AreEqual("Manager", sdkSigner1.Title, "Title was not correctly set");
			Assert.AreEqual("fr", sdkSigner1.Language, "Language was not correctly set");
			Assert.AreEqual("signerWithoutEmail", sdkSigner1.Id, "Signer ID was not correctly set");
			Assert.AreEqual(2, sdkSigner1.SigningOrder, "Signing order was not correctly set");
			Assert.IsTrue(sdkSigner1.CanChangeSigner, "Can change signer flag was not correctly set");
			Assert.IsTrue(sdkSigner1.Locked, "Locked flag was not correctly set");
			Assert.AreEqual("Please sign.", sdkSigner1.Message, "Email message was not correctly set");
			Assert.IsTrue(sdkSigner1.DeliverSignedDocumentsByEmail, "Deliver by email was not correctly set");
			Assert.IsFalse(sdkSigner1.CarbonCopyRecipient, "Carbon copy flag was not correctly set");
			Assert.IsFalse(sdkSigner1.IsPlaceholderSigner(), "Signer without email must not be read as a placeholder");
			CollectionAssert.AreEquivalent(new[] { OneSpanSign.Sdk.NotificationMethod.EMAIL }, sdkSigner1.NotificationMethods.Primary,
				"Notification methods were not correctly set");
		}

		[Test()]
		public void ConvertAPIRoleWithEmptyPrimaryNotificationMethodsToSDK()
		{
			apiRole = DeserializeRole(SignerRoleJsonWithoutEmail("{\"primary\":[]}"));

			sdkSigner1 = new SignerConverter(apiRole).ToSDKSigner();

			Assert.IsNotNull(sdkSigner1, "Signer was not read");
			Assert.AreEqual("", sdkSigner1.Email, "Email was not read as empty");
			Assert.IsNotNull(sdkSigner1.NotificationMethods, "Notification methods were not read");
			CollectionAssert.AreEquivalent(new[] { OneSpanSign.Sdk.NotificationMethod.EMAIL }, sdkSigner1.NotificationMethods.Primary,
				"Empty notification selection was not read as EMAIL");
		}

		private static OneSpanSign.API.Role DeserializeRole(string json)
		{
			return Newtonsoft.Json.JsonConvert.DeserializeObject<OneSpanSign.API.Role>(json,
				new Newtonsoft.Json.JsonSerializerSettings { NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore });
		}

		private static string SignerRoleJsonWithoutEmail(string notificationMethodsJson)
		{
			return "{"
				+ "\"id\":\"signerWithoutEmail\","
				+ "\"name\":\"signerWithoutEmail\","
				+ "\"type\":\"SIGNER\","
				+ "\"index\":2,"
				+ "\"reassign\":true,"
				+ "\"locked\":true,"
				+ "\"emailMessage\":{\"content\":\"Please sign.\"},"
				+ "\"attachmentRequirements\":[],"
				+ "\"signers\":[{"
				+ "\"id\":\"signerWithoutEmail\","
				+ "\"email\":\"\","
				+ "\"firstName\":\"John\","
				+ "\"lastName\":\"Smith\","
				+ "\"company\":\"Acme Inc.\","
				+ "\"title\":\"Manager\","
				+ "\"language\":\"fr\","
				+ "\"phone\":\"\","
				+ "\"delivery\":{\"email\":true,\"download\":true,\"provider\":false},"
				+ "\"auth\":{\"scheme\":\"NONE\",\"challenges\":[]},"
				+ "\"notificationMethods\":" + notificationMethodsJson
				+ "}]"
				+ "}";
		}

	}
}

