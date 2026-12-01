using System.Linq;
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
            Assert.AreEqual("error.validation.signing.attachmentsIncomplete", example.errorSignBeforeUpload);
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.requiredAfterUpload.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.requiredAfterFinish.ToString());
            Assert.AreEqual(RequirementStatus.INCOMPLETE.ToString(), example.optionalAfterFinish.ToString());
            Assert.AreEqual(RequirementStatus.REJECTED.ToString(), example.requiredAfterReject.ToString());
            Assert.AreEqual("error.validation.signing.attachmentsIncomplete", example.errorSignAfterReject);
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.requiredAfterSenderAccept.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.requiredAfterNewUpload.ToString());
            Assert.IsNull(example.errorSignAfterNewUpload);
        }
    }
}
