using NUnit.Framework;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Tests
{
	[TestFixture]
	public class SignerBuilderTest
	{
		[Test]
		public void BuildsSignerWithBasicInformation()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail("joe@email.com")
				.WithFirstName ("Joe")
				.WithLastName("Smith")
				.SigningOrder (2)
				.Build();

			Assert.AreEqual ("joe@email.com", signer.Email);
			Assert.AreEqual ("Joe", signer.FirstName);
			Assert.AreEqual ("Smith", signer.LastName);
			Assert.AreEqual (2, signer.SigningOrder);
		}

		[Test]
		public void SignerEmailCannotBeEmpty()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail (" ").WithFirstName ("Billy").WithLastName ("Bob").Build ());
		}

		[Test]
		public void SignerEmailCannotBeNull()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail (null));
		}

		[Test]
		public void BuildsRegularSignerWithEmptyEmail()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail("")
				.WithCustomId("signerWithoutEmail")
				.WithFirstName("John")
				.WithLastName("Smith")
				.Build();

			Assert.AreEqual("", signer.Email);
			Assert.AreEqual("signerWithoutEmail", signer.Id);
			Assert.AreEqual("John", signer.FirstName);
			Assert.AreEqual("Smith", signer.LastName);
			Assert.IsFalse(signer.IsPlaceholderSigner(), "A signer without email must not be a placeholder");
			Assert.IsFalse(signer.IsGroupSigner(), "A signer without email must not be a group signer");
		}

		[Test]
		public void BuildsSignerWithoutEmailWithEmptyEmail()
		{
			Signer signer = SignerBuilder.NewSignerWithoutEmail().WithFirstName("John").WithLastName("Smith").Build();

			Assert.AreEqual("", signer.Email);
			Assert.IsNull(signer.Id);
			Assert.AreEqual("John", signer.FirstName);
			Assert.AreEqual("Smith", signer.LastName);
			Assert.IsFalse(signer.IsPlaceholderSigner(), "A signer without email must not be a placeholder");
		}

		[Test]
		public void BuildsSignerWithoutEmailWithEmptyEmailAndCustomId()
		{
			Signer signer = SignerBuilder.NewSignerWithoutEmail().WithCustomId("signer1").WithFirstName("John").WithLastName("Smith").Build();

			Assert.AreEqual("", signer.Email);
			Assert.AreEqual("signer1", signer.Id);
		}

		[Test]
		public void SignerWithEmptyEmailStillRequiresFirstAndLastName()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("").WithLastName ("Smith").Build ());
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("").WithFirstName ("John").Build ());
		}

		[Test]
		public void SignerFirstNameCannotBeEmpty()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("billy@bob.com").WithFirstName (" ").WithLastName ("Bob").Build ());
		}

		[Test]
		public void SignerLastNameCannotBeEmpty()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("billy@bob.com").WithFirstName ("Billy").WithLastName (" ").Build ());
		}

		[Test]
		public void CanSpecifyTitleAndCompany()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.WithTitle ("Managing Director")
				.WithCompany ("Acme Inc")
				.Build ();

			Assert.AreEqual ("Managing Director", signer.Title);
			Assert.AreEqual ("Acme Inc", signer.Company);
		}
		
		[Test]
		public void CannotSetSMSNotificationWithoutPhone()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.WithNotificationMethods(NotificationMethodsBuilder.NewNotificationMethods()
					.WithPrimaryMethods(NotificationMethod.EMAIL, NotificationMethod.SMS)
					)
				.Build ());
		}
		
		[Test]
		public void CanSpecifyNotificationMethods()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.WithNotificationMethods(NotificationMethodsBuilder.NewNotificationMethods()
					.WithPhoneNumber("+16356489274")
					.WithPrimaryMethods(NotificationMethod.EMAIL, NotificationMethod.SMS)
				)
				.Build ();
			
			Assert.NotNull(signer.NotificationMethods);
			Assert.IsTrue(signer.NotificationMethods.Primary.Contains(NotificationMethod.EMAIL) && 
			              signer.NotificationMethods.Primary.Contains(NotificationMethod.SMS));
		}

		[Test]
		public void CanAddSMSOnly()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.WithNotificationMethods(NotificationMethodsBuilder.NewNotificationMethods()
					.WithPhoneNumber("+16356489274")
					.WithPrimaryMethods(NotificationMethod.SMS)
				)
				.Build ();

			Assert.NotNull(signer.NotificationMethods);
			Assert.IsTrue(signer.NotificationMethods.Primary.Contains(NotificationMethod.SMS));
			Assert.IsFalse(signer.NotificationMethods.Primary.Contains(NotificationMethod.EMAIL));
		}

		[Test]
		public void AuthenticationDefaultsToEmail()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.Build ();

			Assert.AreEqual (AuthenticationMethod.EMAIL, signer.AuthenticationMethod);
		}

		[Test]
		public void ProvidingQuestionsAndAnswersSetsAuthenticationMethodToChallenge()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.ChallengedWithQuestions (ChallengeBuilder.FirstQuestion("What's your favorite sport?")
					                          .Answer("golf"))
				.Build ();

			Assert.AreEqual (AuthenticationMethod.CHALLENGE, signer.AuthenticationMethod);
		}

		[Test]
		public void SavesProvidesQuestionsAndAnswers()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
					.WithLastName ("Bob")
					.ChallengedWithQuestions (ChallengeBuilder.FirstQuestion("What's your favorite sport?")
					                          .Answer("golf")
					                          .SecondQuestion("Do you have a pet?")
					                          .Answer("yes"))
					.Build ();

			Assert.AreEqual (signer.ChallengeQuestion[0], new Challenge("What's your favorite sport?", "golf", Challenge.MaskOptions.None));
			Assert.AreEqual (signer.ChallengeQuestion[1], new Challenge("Do you have a pet?", "yes", Challenge.MaskOptions.None));
		}

		[Test]
		public void CannotProvideQuestionWithoutAnswer()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.ChallengedWithQuestions (ChallengeBuilder.FirstQuestion("What's your favorite sport?"))
				.Build ());
		}

		[Test]
		public void ProvidingSignerCellPhoneNumberSetsUpSMSAuthentication() 
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
				.WithLastName ("Bob")
				.WithSMSSentTo ("1112223333")
				.Build ();

			Assert.AreEqual (AuthenticationMethod.SMS, signer.AuthenticationMethod);
			Assert.AreEqual ("1112223333", signer.AuthPhoneNumber);
		}

        [Test]
        public void SetsUpSSOAuthentication ()
        {
            Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
                .WithFirstName ("Billy")
                .WithLastName ("Bob")
                .WithSSOAuthentication ()
                .Build ();

            Assert.AreEqual (AuthenticationMethod.SSO, signer.AuthenticationMethod);
        }
        
        [Test]
        public void SetsUpIDVAuthentication ()
        {
	        Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
		        .WithFirstName ("Billy")
		        .WithLastName ("Bob")
		        .WithIDVAuthentication(IdvWorkflowBuilder.NewIdvWorkflow("00000000-0000-0001-0000-200000000055")
			        .WithType("DVF")
			        .WithTenant("oss")
			        .Build())
		        .Build ();

	        Assert.AreEqual (AuthenticationMethod.IDV, signer.AuthenticationMethod);
        }

		[Test]
		public void EmptyPhoneNumberNotAllowed()
		{
            Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
					.WithLastName ("Bob")
					.WithSMSSentTo (" ")
					.Build ());
		}

		[Test]
		public void CanConfigureSignedDocumentDelivery()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail ("billy@bob.com")
				.WithFirstName ("Billy")
					.WithLastName ("Bob")
					.DeliverSignedDocumentsByEmail()
					.Build ();

			Assert.IsTrue (signer.DeliverSignedDocumentsByEmail);
		}

		[Test]
		public void CanSetAndGetAttachmentRequirements()
		{
			AttachmentRequirement attachmentRequirement = AttachmentRequirementBuilder.NewAttachmentRequirementWithName("Driver's license")
				.WithDescription("Please upload scanned driver's license.")
				.IsRequiredAttachment()
				.Build();

			Signer signer = SignerBuilder.NewSignerWithEmail("billy@bob.com")
				.WithFirstName("Billy")
				.WithLastName("Bob")
				.WithAttachmentRequirement(attachmentRequirement)
				.Build();

			Assert.AreEqual(signer.Attachments.Count, 1);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Name, attachmentRequirement.Name);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Description, attachmentRequirement.Description);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Required, attachmentRequirement.Required);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Status, attachmentRequirement.Status);
		}

		[Test]
		public void CanAddTwoAttachmentRequirement()
		{
			AttachmentRequirement attachmentRequirement1 = AttachmentRequirementBuilder.NewAttachmentRequirementWithName("Driver's license")
				.WithDescription("Please upload scanned driver's license.")
				.IsRequiredAttachment()
				.Build();
			AttachmentRequirement attachmentRequirement2 = AttachmentRequirementBuilder.NewAttachmentRequirementWithName("Medicare card")
				.WithDescription("Please upload scanned medicare card.")
				.IsRequiredAttachment()
				.Build();

			Signer signer = SignerBuilder.NewSignerWithEmail("billy@bob.com")
				.WithFirstName("Billy")
				.WithLastName("Bob")
				.WithAttachmentRequirement(attachmentRequirement1)
				.WithAttachmentRequirement(attachmentRequirement2)
				.Build();

			Assert.AreEqual(signer.Attachments.Count, 2);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Name, attachmentRequirement1.Name);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Description, attachmentRequirement1.Description);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Required, attachmentRequirement1.Required);
			Assert.AreEqual(signer.GetAttachmentRequirement("Driver's license").Status, attachmentRequirement1.Status);
			Assert.AreEqual(signer.GetAttachmentRequirement("Medicare card").Name, attachmentRequirement2.Name);
			Assert.AreEqual(signer.GetAttachmentRequirement("Medicare card").Description, attachmentRequirement2.Description);
			Assert.AreEqual(signer.GetAttachmentRequirement("Medicare card").Required, attachmentRequirement2.Required);
			Assert.AreEqual(signer.GetAttachmentRequirement("Medicare card").Status.ToString(), attachmentRequirement2.Status.ToString());
		}

		[Test]
		public void CanBuildCarbonCopyRecipient()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail("carboncopy@blow.com")
				.WithFirstName("Joe")
				.WithLastName("Blow")
				.AsCarbonCopyRecipient()
				.Build();

			Assert.IsTrue(signer.CarbonCopyRecipient);
		}

		[Test]
		public void SignerIsNotACarbonCopyRecipientByDefault()
		{
			Signer signer = SignerBuilder.NewSignerWithEmail("carboncopy@blow.com")
				.WithFirstName("Joe")
				.WithLastName("Blow")
				.Build();

			Assert.IsFalse(signer.CarbonCopyRecipient);
		}

		[Test]
		public void CarbonCopyRecipientCannotBeAPlaceholder()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewSignerPlaceholder(new Placeholder("placeholderId"))
				.AsCarbonCopyRecipient()
				.Build());
		}

		[Test]
		public void CarbonCopyRecipientCannotBeANewPlaceholderSigner()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewPlaceholderSigner(new PlaceholderSigner("placeholderId"))
				.AsCarbonCopyRecipient()
				.Build());
		}

		[Test]
		public void CarbonCopyRecipientCannotBeAGroupSigner()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewSignerFromGroup(new GroupId("groupId"))
				.AsCarbonCopyRecipient()
				.Build());
		}

		[Test]
		public void CarbonCopyRecipientCannotBeAnAdHocGroupSigner()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewAdHocGroupSigner("adHocGroupName", "adHocGroupSignerId")
				.AsCarbonCopyRecipient()
				.Build());
		}

		[Test]
		public void CarbonCopyRecipientCannotBeReassignable()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail("carboncopy@blow.com")
				.WithFirstName("Joe")
				.WithLastName("Blow")
				.CanChangeSigner()
				.AsCarbonCopyRecipient()
				.Build());
		}

		[Test]
		public void CarbonCopyRecipientCannotBeASpecifier()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail("carboncopy@blow.com")
				.WithFirstName("Joe")
				.WithLastName("Blow")
				.WithSpecifier(true)
				.AsCarbonCopyRecipient()
				.Build());
		}

		[Test]
		public void CarbonCopyRecipientCannotHaveAttachmentRequirements()
		{
			Assert.Throws<OssException>(() => SignerBuilder.NewSignerWithEmail("carboncopy@blow.com")
				.WithFirstName("Joe")
				.WithLastName("Blow")
				.AsCarbonCopyRecipient()
				.WithAttachmentRequirement(AttachmentRequirementBuilder.NewAttachmentRequirementWithName("driver license")
					.WithDescription("Please upload your scanned driver license.")
					.IsRequiredAttachment()
					.Build())
				.Build());
		}
	}
} 	