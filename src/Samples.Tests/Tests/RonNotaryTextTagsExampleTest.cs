using System.Collections.Generic;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture()]
    public class RonNotaryTextTagsExampleTest
    {
        [Test()]
        [Ignore("Requires the notary and Remote Online Notarization account features ON, and a sender who is a notary with a RON commission.")]
        public void VerifyResult()
        {
            RonNotaryTextTagsExample example = new RonNotaryTextTagsExample();
            example.Run();

            DocumentPackage documentPackage = example.RetrievedPackage;

            Assert.AreEqual(true, documentPackage.Notarized);
            Assert.AreEqual(example.NOTARY_ROLE_ID, documentPackage.NotaryRoleId);
            Assert.AreEqual(true, documentPackage.Settings.RemoteOnlineNotarization);

            Document document = documentPackage.GetDocument(example.DOCUMENT_NAME);
            Assert.AreEqual(2, document.Signatures.Count);

            CollectionAssert.AreEquivalent(example.NOTARY_FIELD_NAMES,
                                           FieldNamesOf(SignatureNamed(document, example.NOTARY_SIGNATURE_NAME)));
            CollectionAssert.IsEmpty(FieldNamesOf(SignatureNamed(document, example.SIGNER_SIGNATURE_NAME)));
        }

        private static Signature SignatureNamed(Document document, string name)
        {
            foreach (Signature signature in document.Signatures)
            {
                if (name.Equals(signature.Name))
                {
                    return signature;
                }
            }
            Assert.Fail("No signature named " + name + " in document " + document.Name);
            return null;
        }

        private static IList<string> FieldNamesOf(Signature signature)
        {
            IList<string> names = new List<string>();
            foreach (Field field in signature.Fields)
            {
                names.Add(field.Name);
            }
            return names;
        }
    }
}
