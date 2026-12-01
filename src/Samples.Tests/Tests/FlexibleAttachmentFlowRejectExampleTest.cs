using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowRejectExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowRejectExample example = new FlexibleAttachmentFlowRejectExample();
            example.Run();

            Assert.AreEqual(RequirementStatus.REJECTED.ToString(), example.statusAfterReject.ToString());
            Assert.AreEqual(FlexibleAttachmentFlowRejectExample.REJECTION_REASON, example.senderComment);
            Assert.AreEqual(RequirementStatus.INCOMPLETE.ToString(), example.statusAfterNewUpload.ToString());
            Assert.AreEqual(RequirementStatus.SUBMITTED.ToString(), example.statusAfterSecondFinish.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.statusAfterAccept.ToString());
        }
    }
}
