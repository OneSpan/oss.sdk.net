using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowSendChecksExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowSendChecksExample example = new FlexibleAttachmentFlowSendChecksExample();
            example.Run();

            Assert.AreEqual("error.validation.attachmentFlow.noAttachmentRequest", example.errorSendWithoutAttachment);
            Assert.AreEqual("error.validation.attachmentFlow.noRequiredAttachmentRequest", example.errorSendReviewWithoutRequired);
            Assert.AreEqual(AttachmentFlow.UPLOAD_AFTER_SIGNING, example.inPersonAttachmentFlow);
        }
    }
}
