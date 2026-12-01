using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowTemplateExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowTemplateExample example = new FlexibleAttachmentFlowTemplateExample();
            example.Run();

            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, example.templateAttachmentFlow);
            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, example.retrievedAttachmentFlow);
        }
    }
}
