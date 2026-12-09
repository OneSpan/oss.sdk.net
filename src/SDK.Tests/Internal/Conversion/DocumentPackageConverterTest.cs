using NUnit.Framework;
using System;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;
using System.Globalization;
using OneSpanSign.API;

namespace SDK.Tests
{
    [TestFixture()]
    public class DocumentPackageConverterTest
    {
		private OneSpanSign.Sdk.DocumentPackage sdkPackage1 = null;
		private OneSpanSign.API.Package apiPackage1 = null;
		private OneSpanSign.API.Package apiPackage2 = null;
		private DocumentPackageConverter converter = null;

		[Test()]
		public void ConvertNullSDKToAPI()
		{
			sdkPackage1 = null;
			converter = new DocumentPackageConverter(sdkPackage1);
			Assert.IsNull(converter.ToAPIPackage());
		}

		[Test()]
		public void ConvertNullAPIToAPI()
		{
			apiPackage1 = null;
			converter = new DocumentPackageConverter(apiPackage1);
			Assert.IsNull(converter.ToAPIPackage());
		}

		[Test()]
		public void ConvertAPIToAPI()
		{
			apiPackage1 = CreateTypicalAPIPackage();
			converter = new DocumentPackageConverter(apiPackage1);
			apiPackage2 = converter.ToAPIPackage();

			Assert.IsNotNull(apiPackage2);
			Assert.AreEqual(apiPackage2, apiPackage1);
		}

        [Test()]
        public void ConvertAPIToSDK()
        {
            apiPackage1 = CreateTypicalAPIPackage();
            sdkPackage1 = new DocumentPackageConverter(apiPackage1).ToSDKPackage();

            Assert.IsNotNull(sdkPackage1);
            Assert.AreEqual(apiPackage1.Id, sdkPackage1.Id.Id);
            Assert.AreEqual(apiPackage1.Autocomplete, sdkPackage1.Autocomplete);
            Assert.AreEqual(apiPackage1.Description, sdkPackage1.Description);
            Assert.AreEqual(apiPackage1.Due, sdkPackage1.ExpiryDate);
            Assert.AreEqual(apiPackage1.Status.ToString(), sdkPackage1.Status.ToString());
            Assert.AreEqual(apiPackage1.Name, sdkPackage1.Name);
            Assert.AreEqual(apiPackage1.Messages[0].Content, sdkPackage1.Messages[0].Content);
            Assert.AreEqual(apiPackage1.Messages[0].Created, sdkPackage1.Messages[0].Created);
            Assert.AreEqual(apiPackage1.Messages[0].Status.ToString(), sdkPackage1.Messages[0].Status.ToString());
            Assert.AreEqual(apiPackage1.Messages[0].From.FirstName, sdkPackage1.Messages[0].From.FirstName);
            Assert.AreEqual(apiPackage1.Messages[0].From.LastName, sdkPackage1.Messages[0].From.LastName);
            Assert.AreEqual(apiPackage1.Messages[0].From.Email, sdkPackage1.Messages[0].From.Email);
            Assert.AreEqual(apiPackage1.Messages[0].To[0].FirstName, sdkPackage1.Messages[0].To["email2@email.com"].FirstName);
            Assert.AreEqual(apiPackage1.Messages[0].To[0].LastName, sdkPackage1.Messages[0].To["email2@email.com"].LastName);
            Assert.AreEqual(apiPackage1.Messages[0].To[0].Email, sdkPackage1.Messages[0].To["email2@email.com"].Email);
            Assert.AreEqual(apiPackage1.Sender.Email, sdkPackage1.SenderInfo.Email);
            Assert.AreEqual(apiPackage1.Created, sdkPackage1.CreatedDate);
            Assert.AreEqual(apiPackage1.Notarized, sdkPackage1.Notarized);
            Assert.AreEqual(apiPackage1.NotaryRoleId, sdkPackage1.NotaryRoleId);

        }

		[Test()]
		public void ConvertSDKToAPI()
		{
			sdkPackage1 = CreateTypicalSDKDocumentPackage();
			apiPackage1 = new DocumentPackageConverter(sdkPackage1).ToAPIPackage();

			Assert.IsNotNull(apiPackage1);
            Assert.AreEqual(apiPackage1.Id, sdkPackage1.Id.ToString());
			Assert.AreEqual(apiPackage1.Name, sdkPackage1.Name);
			Assert.AreEqual(apiPackage1.Description, sdkPackage1.Description);
			Assert.AreEqual(apiPackage1.EmailMessage, sdkPackage1.EmailMessage);
			Assert.AreEqual(apiPackage1.Language, sdkPackage1.Language.ToString());
			Assert.AreEqual(apiPackage1.Due, sdkPackage1.ExpiryDate);
			Assert.AreEqual(apiPackage1.Status, sdkPackage1.Status.getApiValue());
			Assert.AreEqual(apiPackage1.Notarized, sdkPackage1.Notarized);
			Assert.AreEqual(apiPackage1.NotaryRoleId, sdkPackage1.NotaryRoleId);
		}

		// The API gives an empty notary role id to a package with no notary. The SDK package then has none.
		[Test()]
		public void ConvertAPIPackageWithNoNotaryToSDKLeavesTheNotaryRoleIdNull()
		{
			apiPackage1 = CreateTypicalAPIPackage();
			apiPackage1.NotaryRoleId = "";

			sdkPackage1 = new DocumentPackageConverter(apiPackage1).ToSDKPackage();

			Assert.IsNull(sdkPackage1.NotaryRoleId);
		}

		private const string FIRST_SIGNER_ID = "firstSignerWithoutEmail";
		private const string SECOND_SIGNER_ID = "secondSignerWithoutEmail";
		private const string FIRST_API_SIGNER_ID = "firstBackendSignerId";
		private const string SECOND_API_SIGNER_ID = "secondBackendSignerId";

		[Test()]
		public void ConvertPackageWithTwoSignersWithoutEmailAssignsSignaturesById()
		{
			sdkPackage1 = PackageBuilder.NewPackageNamed("Signers without email")
				.WithSigner(SignerBuilder.NewSignerWithoutEmail()
					.WithCustomId(FIRST_SIGNER_ID)
					.WithFirstName("John")
					.WithLastName("Smith"))
				.WithSigner(SignerBuilder.NewSignerWithoutEmail()
					.WithCustomId(SECOND_SIGNER_ID)
					.WithFirstName("Jane")
					.WithLastName("Doe"))
				.WithDocument(DocumentBuilder.NewDocumentNamed("Contract")
					.FromStream(new System.IO.MemoryStream(new byte[0]), DocumentType.PDF)
					.WithSignature(SignatureBuilder.SignatureFor(new Placeholder(FIRST_SIGNER_ID))
						.OnPage(0)
						.AtPosition(100, 100))
					.WithSignature(SignatureBuilder.SignatureFor(new Placeholder(SECOND_SIGNER_ID))
						.OnPage(0)
						.AtPosition(100, 300)))
				.Build();

			apiPackage1 = new DocumentPackageConverter(sdkPackage1).ToAPIPackage();

			Assert.AreEqual(2, apiPackage1.Roles.Count, "Both signers must have their own role");
			Assert.AreEqual(FIRST_SIGNER_ID, apiPackage1.Roles[0].Id, "First role id was not set from the custom id");
			Assert.AreEqual("", apiPackage1.Roles[0].Signers[0].Email, "First signer email was not kept empty");
			Assert.AreEqual(FIRST_SIGNER_ID, apiPackage1.Roles[0].Signers[0].Id, "First signer id must equal its role id");
			Assert.AreEqual(SECOND_SIGNER_ID, apiPackage1.Roles[1].Id, "Second role id was not set from the custom id");
			Assert.AreEqual("", apiPackage1.Roles[1].Signers[0].Email, "Second signer email was not kept empty");
			Assert.AreEqual(SECOND_SIGNER_ID, apiPackage1.Roles[1].Signers[0].Id, "Second signer id must equal its role id");

			OneSpanSign.API.Document apiDocument =
				new DocumentConverter(sdkPackage1.GetDocument("Contract")).ToAPIDocument(apiPackage1);

			Assert.AreEqual(2, apiDocument.Approvals.Count, "Both signatures must be converted");
			Assert.AreEqual(FIRST_SIGNER_ID, apiDocument.Approvals[0].Role, "First signature was not assigned to the first signer's role");
			Assert.AreEqual(SECOND_SIGNER_ID, apiDocument.Approvals[1].Role, "Second signature was not assigned to the second signer's role");
		}

		[Test()]
		public void ConvertAPIPackageWithTwoSignersWithoutEmailToSDK()
		{
			apiPackage1 = DeserializePackage("{"
				+ "\"id\":\"packageId\","
				+ "\"name\":\"Signers without email\","
				+ "\"status\":\"DRAFT\","
				+ "\"autocomplete\":true,"
				+ "\"roles\":["
				+ RoleJsonWithoutEmail(FIRST_SIGNER_ID, "John", "Smith", 1)
				+ ","
				+ RoleJsonWithoutEmail(SECOND_SIGNER_ID, "Jane", "Doe", 2)
				+ "]}");

			sdkPackage1 = new DocumentPackageConverter(apiPackage1).ToSDKPackage();

			Assert.AreEqual(2, sdkPackage1.Signers.Count, "Both signers must be read");
			OneSpanSign.Sdk.Signer first = SignerById(sdkPackage1, FIRST_SIGNER_ID);
			OneSpanSign.Sdk.Signer second = SignerById(sdkPackage1, SECOND_SIGNER_ID);
			Assert.IsNotNull(first, "First signer was not found by id");
			Assert.AreEqual("", first.Email, "First signer email was not read as empty");
			Assert.AreEqual("John", first.FirstName, "First signer first name was not read");
			Assert.IsNotNull(second, "Second signer was not found by id");
			Assert.AreEqual("", second.Email, "Second signer email was not read as empty");
			Assert.AreEqual("Jane", second.FirstName, "Second signer first name was not read");
		}

		[Test()]
		public void ReadSignaturesOfTwoSignersWithoutEmailKeepTheirRolesWhenSentBack()
		{
			apiPackage1 = DeserializePackage("{"
				+ "\"id\":\"packageId\","
				+ "\"name\":\"Signers without email\","
				+ "\"status\":\"DRAFT\","
				+ "\"autocomplete\":true,"
				+ "\"roles\":["
				+ RoleJsonWithoutEmail(FIRST_SIGNER_ID, "John", "Smith", 1)
				+ ","
				+ RoleJsonWithoutEmail(SECOND_SIGNER_ID, "Jane", "Doe", 2)
				+ "],"
				+ "\"documents\":[{"
				+ "\"id\":\"documentId\","
				+ "\"name\":\"Contract\","
				+ "\"index\":0,"
				+ "\"approvals\":["
				+ ApprovalJson("firstSignature", FIRST_SIGNER_ID, 100)
				+ ","
				+ ApprovalJson("secondSignature", SECOND_SIGNER_ID, 300)
				+ "]}]"
				+ "}");

			sdkPackage1 = new DocumentPackageConverter(apiPackage1).ToSDKPackage();
			OneSpanSign.API.Document sentBack =
				new DocumentConverter(sdkPackage1.GetDocument("Contract")).ToAPIDocument(apiPackage1);

			System.Collections.Generic.Dictionary<string, string> roleBySignatureId = new System.Collections.Generic.Dictionary<string, string>();
			foreach (OneSpanSign.API.Approval approval in sentBack.Approvals)
			{
				roleBySignatureId[approval.Id] = approval.Role;
			}
			Assert.AreEqual(FIRST_SIGNER_ID, roleBySignatureId["firstSignature"], "First signature was not kept on the first signer's role");
			Assert.AreEqual(SECOND_SIGNER_ID, roleBySignatureId["secondSignature"], "Second signature was not kept on the second signer's role");
		}

		// Without a custom id the backend gives the role and its signer different ids; the SDK uses the role id.
		[Test()]
		public void ReadSignersWithoutEmailWhoseRoleIdDiffersFromSignerIdUseTheRoleId()
		{
			apiPackage1 = DeserializePackage("{"
				+ "\"id\":\"packageId\","
				+ "\"name\":\"Signers without email\","
				+ "\"status\":\"DRAFT\","
				+ "\"autocomplete\":true,"
				+ "\"roles\":["
				+ RoleJsonWithoutEmail("role1", FIRST_API_SIGNER_ID, "John", "Smith", 1)
				+ ","
				+ RoleJsonWithoutEmail("role2", SECOND_API_SIGNER_ID, "Jane", "Doe", 2)
				+ "],"
				+ "\"documents\":[{"
				+ "\"id\":\"documentId\","
				+ "\"name\":\"Contract\","
				+ "\"index\":0,"
				+ "\"approvals\":["
				+ ApprovalJson("firstSignature", "role1", 100)
				+ ","
				+ ApprovalJson("secondSignature", "role2", 300)
				+ "]}]"
				+ "}");

			sdkPackage1 = new DocumentPackageConverter(apiPackage1).ToSDKPackage();

			Assert.IsNotNull(SignerById(sdkPackage1, "role1"), "First signer was not found by its role id");
			Assert.IsNotNull(SignerById(sdkPackage1, "role2"), "Second signer was not found by its role id");
			Assert.IsNull(SignerById(sdkPackage1, FIRST_API_SIGNER_ID), "First signer id must not be the API signer id");
			Assert.IsNull(SignerById(sdkPackage1, SECOND_API_SIGNER_ID), "Second signer id must not be the API signer id");

			System.Collections.Generic.Dictionary<string, string> signerFirstNameBySignatureId = new System.Collections.Generic.Dictionary<string, string>();
			foreach (OneSpanSign.Sdk.Signature signature in sdkPackage1.GetDocument("Contract").Signatures)
			{
				Assert.IsNotNull(signature.RoleId, "Signature has no role id");
				OneSpanSign.Sdk.Signer signer = SignerById(sdkPackage1, signature.RoleId.Id);
				Assert.IsNotNull(signer, "Signature role id does not match a signer id");
				signerFirstNameBySignatureId[signature.Id.Id] = signer.FirstName;
			}
			Assert.AreEqual("John", signerFirstNameBySignatureId["firstSignature"], "First signature is not on the first signer");
			Assert.AreEqual("Jane", signerFirstNameBySignatureId["secondSignature"], "Second signature is not on the second signer");

			OneSpanSign.API.Package sentBackPackage = new DocumentPackageConverter(sdkPackage1).ToAPIPackage();
			Assert.AreEqual("role1", sentBackPackage.Roles[0].Id, "First role id was not sent back");
			Assert.AreEqual("role2", sentBackPackage.Roles[1].Id, "Second role id was not sent back");

			System.Collections.Generic.Dictionary<string, string> roleBySignatureId = new System.Collections.Generic.Dictionary<string, string>();
			foreach (OneSpanSign.API.Approval approval in new DocumentConverter(sdkPackage1.GetDocument("Contract")).ToAPIDocument(apiPackage1).Approvals)
			{
				roleBySignatureId[approval.Id] = approval.Role;
			}
			Assert.AreEqual("role1", roleBySignatureId["firstSignature"], "First signature was not kept on the first role");
			Assert.AreEqual("role2", roleBySignatureId["secondSignature"], "Second signature was not kept on the second role");
		}

		[Test()]
		public void ReadDeclineMessageFromSignerWithoutEmail()
		{
			apiPackage1 = DeserializePackage("{"
				+ "\"id\":\"packageId\","
				+ "\"name\":\"Declined by a signer without email\","
				+ "\"status\":\"DECLINED\","
				+ "\"autocomplete\":true,"
				+ "\"roles\":["
				+ RoleJsonWithoutEmail(FIRST_SIGNER_ID, "John", "Smith", 1)
				+ "],"
				+ "\"messages\":[{"
				+ "\"from\":{\"id\":\"" + FIRST_SIGNER_ID + "\",\"email\":\"\",\"firstName\":\"John\",\"lastName\":\"Smith\"},"
				+ "\"to\":[],"
				+ "\"content\":\"decline reason\","
				+ "\"status\":\"NEW\""
				+ "}]"
				+ "}");

			sdkPackage1 = new DocumentPackageConverter(apiPackage1).ToSDKPackage();

			Assert.AreEqual(1, sdkPackage1.Messages.Count, "The decline message was not read");
			OneSpanSign.Sdk.Message message = sdkPackage1.Messages[0];
			Assert.AreEqual("", message.From.Email, "Message sender email was not read as empty");
			Assert.AreEqual(FIRST_SIGNER_ID, message.From.Id, "Message sender id was not kept");
			Assert.AreEqual("John", message.From.FirstName, "Message sender first name was not read");
			Assert.AreEqual("decline reason", message.Content, "Message content was not read");
			Assert.AreEqual(0, message.To.Count, "The decline message must have no recipients");
		}

		private static OneSpanSign.Sdk.Signer SignerById(OneSpanSign.Sdk.DocumentPackage documentPackage, string id)
		{
			foreach (OneSpanSign.Sdk.Signer signer in documentPackage.Signers)
			{
				if (id.Equals(signer.Id))
				{
					return signer;
				}
			}
			return null;
		}

		private static OneSpanSign.API.Package DeserializePackage(string json)
		{
			return Newtonsoft.Json.JsonConvert.DeserializeObject<OneSpanSign.API.Package>(json,
				new Newtonsoft.Json.JsonSerializerSettings { NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore });
		}

		private static string ApprovalJson(string id, string roleId, int top)
		{
			return "{"
				+ "\"id\":\"" + id + "\","
				+ "\"role\":\"" + roleId + "\","
				+ "\"optional\":false,"
				+ "\"disabled\":false,"
				+ "\"enforceCaptureSignature\":false,"
				+ "\"fields\":[{"
				+ "\"id\":\"" + id + "Field\","
				+ "\"type\":\"SIGNATURE\","
				+ "\"subtype\":\"FULLNAME\","
				+ "\"page\":0,"
				+ "\"left\":100,"
				+ "\"top\":" + top + ","
				+ "\"width\":200,"
				+ "\"height\":50"
				+ "}]"
				+ "}";
		}

		private static string RoleJsonWithoutEmail(string id, string firstName, string lastName, int index)
		{
			return RoleJsonWithoutEmail(id, id, firstName, lastName, index);
		}

		private static string RoleJsonWithoutEmail(string roleId, string signerId, string firstName, string lastName, int index)
		{
			return "{"
				+ "\"id\":\"" + roleId + "\","
				+ "\"name\":\"" + roleId + "\","
				+ "\"type\":\"SIGNER\","
				+ "\"index\":" + index + ","
				+ "\"reassign\":false,"
				+ "\"locked\":false,"
				+ "\"signers\":[{"
				+ "\"id\":\"" + signerId + "\","
				+ "\"email\":\"\","
				+ "\"firstName\":\"" + firstName + "\","
				+ "\"lastName\":\"" + lastName + "\","
				+ "\"auth\":{\"scheme\":\"NONE\",\"challenges\":[]},"
				+ "\"notificationMethods\":{\"primary\":[]}"
				+ "}]"
				+ "}";
		}

		private OneSpanSign.Sdk.DocumentPackage CreateTypicalSDKDocumentPackage()
		{
			OneSpanSign.Sdk.DocumentPackage sdkDocumentPackage = PackageBuilder.NewPackageNamed("SDK Package Name")
                .WithID(new PackageId("packageId"))
                .WithStatus(DocumentPackageStatus.DRAFT)
				.DescribedAs("typical description")
				.WithEmailMessage("typical email message")
				.WithLanguage(CultureInfo.GetCultureInfo("zh-CN"))
				.WithNotarized(true)
				.WithNotaryRoleId("notaryRoleId")
				.Build();

			return sdkDocumentPackage;
		}

		private OneSpanSign.API.Package CreateTypicalAPIPackage()
		{
            User fromUser = new User
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "email@email.com"
            };

            User toUser = new User
            {
                FirstName = "Patty",
                LastName = "Galant",
                Email = "email2@email.com"
            };

            OneSpanSign.API.Sender sender = new OneSpanSign.API.Sender
            {
                Email = "sender@email.com"
            };

            OneSpanSign.API.Message apiMessage = new OneSpanSign.API.Message
            {
                Content = "opt-out reason",
                Status = OneSpanSign.Sdk.MessageStatus.NEW.getApiValue(),
                Created = DateTime.Now,
                From = fromUser
            };
            apiMessage.AddTo(toUser);

            OneSpanSign.API.Package apiPackage = new OneSpanSign.API.Package
            {
                Id = "1",
                Language = "zh-CN",
                Autocomplete = true,
                Consent = "Consent",
                Completed = new DateTime?(),
                Description = "API document package description",
                Due = new DateTime?(),
                Name = "API package name",
                Status = DocumentPackageStatus.DRAFT.getApiValue(),
                Created = DateTime.Now,
                Sender = sender,
                Notarized = true,
                NotaryRoleId = "notaryRoleId"
            };
            apiPackage.AddMessage(apiMessage);

			return apiPackage;
		}
    }
}

