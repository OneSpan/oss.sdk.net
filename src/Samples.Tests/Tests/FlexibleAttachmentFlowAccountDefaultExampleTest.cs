using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowAccountDefaultExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowAccountDefaultExample example = new FlexibleAttachmentFlowAccountDefaultExample();
            example.Run();

            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, example.accountDefault);
            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, example.retrievedAttachmentFlow);
        }
    }
}
