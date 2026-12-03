using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture()]
    public class SignersWithoutEmailExampleTest
    {
        [Ignore("Requires the optionalSignerEmail account feature ON.")]
        [Test()]
        public void VerifyResult()
        {
            SignersWithoutEmailExample example = new SignersWithoutEmailExample();
            example.Run();

            DocumentPackage documentPackage = example.RetrievedPackage;

            Signer first = documentPackage.Signers.FirstOrDefault(s => s.Id == SignersWithoutEmailExample.FIRST_SIGNER_ID);
            Signer second = documentPackage.Signers.FirstOrDefault(s => s.Id == SignersWithoutEmailExample.SECOND_SIGNER_ID);
            Assert.IsNotNull(first, "First signer was not read");
            Assert.AreEqual("", first.Email, "First signer email was not read as empty");
            Assert.AreEqual("John", first.FirstName, "First signer first name was not read");
            Assert.IsNotNull(second, "Second signer was not read");
            Assert.AreEqual("", second.Email, "Second signer email was not read as empty");
            Assert.AreEqual("Jane", second.FirstName, "Second signer first name was not read");

            List<string> signatureRoles = new List<string>();
            foreach (Signature signature in documentPackage.GetDocument(SignersWithoutEmailExample.DOCUMENT_NAME).Signatures)
            {
                Assert.IsNotNull(signature.RoleId, "Signature has no role id");
                signatureRoles.Add(signature.RoleId.Id);
            }
            CollectionAssert.AreEquivalent(
                new[] { SignersWithoutEmailExample.FIRST_SIGNER_ID, SignersWithoutEmailExample.SECOND_SIGNER_ID },
                signatureRoles,
                "Each signature must be assigned to its own signer's role");
        }
    }
}
