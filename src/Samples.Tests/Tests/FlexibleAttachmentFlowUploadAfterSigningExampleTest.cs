using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowUploadAfterSigningExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowUploadAfterSigningExample example = new FlexibleAttachmentFlowUploadAfterSigningExample();
            example.Run();

            Assert.AreEqual(AttachmentFlow.UPLOAD_AFTER_SIGNING, example.retrievedAttachmentFlow);
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.afterUpload.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.afterFinish.ToString());
        }
    }
}
