using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowTaskOrderLockExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowTaskOrderLockExample example = new FlexibleAttachmentFlowTaskOrderLockExample();
            example.Run();

            Assert.AreEqual("error.validation.updateAttachments.notActivePackage", example.errorFinishOnDraft);
            Assert.AreEqual("error.validation.attachment.taskOrderLocked", example.errorChangeTaskOrder);
            Assert.AreEqual(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, example.attachmentFlowAfterChange);
            Assert.AreEqual(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, example.attachmentFlowAfterSend);
        }
    }
}
