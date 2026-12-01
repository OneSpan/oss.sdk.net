using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowMultipleSignersExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowMultipleSignersExample example = new FlexibleAttachmentFlowMultipleSignersExample();
            example.Run();

            Assert.AreEqual("error.validation.signing.attachmentsNotReleased", example.errorSignAfterFirstAcceptance);
            Assert.IsNull(example.errorSigner1SignAfterRelease);
            Assert.IsNull(example.errorSigner2SignAfterRelease);
        }
    }
}
