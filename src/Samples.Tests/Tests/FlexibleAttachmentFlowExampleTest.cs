using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowExample example = new FlexibleAttachmentFlowExample();
            example.Run();

            Assert.AreEqual(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING, example.retrievedAttachmentFlow);
            Assert.AreEqual(RequirementStatus.INCOMPLETE.ToString(), example.statusAfterUpload.ToString());
            Assert.AreEqual(RequirementStatus.SUBMITTED.ToString(), example.statusAfterFinish.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.optionalStatusAfterFinish.ToString());
            Assert.IsNotNull(example.versionAfterFinish);
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.statusAfterAccept.ToString());
        }
    }
}
