using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowUploadBeforeSigningExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowUploadBeforeSigningExample example = new FlexibleAttachmentFlowUploadBeforeSigningExample();
            example.Run();

            Assert.AreEqual(AttachmentFlow.UPLOAD_BEFORE_SIGNING, example.retrievedAttachmentFlow);
            Assert.AreEqual(RequirementStatus.INCOMPLETE.ToString(), example.statusAfterUpload.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.statusAfterFinish.ToString());
        }
    }
}
