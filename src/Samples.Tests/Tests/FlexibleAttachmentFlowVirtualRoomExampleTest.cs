using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowVirtualRoomExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowVirtualRoomExample example = new FlexibleAttachmentFlowVirtualRoomExample();
            example.Run();

            if (!example.hostInvited)
            {
                Assert.Ignore("The account has no free sender seat to invite the Virtual Room host");
            }
            Assert.AreEqual(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, example.attachmentFlowBeforeSend);
            Assert.AreEqual(AttachmentFlow.UPLOAD_AFTER_SIGNING, example.attachmentFlowAfterSend);
        }
    }
}
