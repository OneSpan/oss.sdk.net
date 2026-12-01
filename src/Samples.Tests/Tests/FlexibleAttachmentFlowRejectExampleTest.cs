using System.Linq;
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

            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.passportAfterReview.ToString());
            Assert.AreEqual(RequirementStatus.REJECTED.ToString(), example.proofAfterReview.ToString());
            Assert.AreEqual(FlexibleAttachmentFlowRejectExample.REASON, example.rejectReason);
            Assert.AreEqual("error.validation.attachments.rejectedNotReplaced", example.errorFinishBeforeNewFile);
            Assert.AreEqual("error.validation.attachments.lockedAfterSubmission", example.errorUploadToAccepted);
            Assert.AreEqual("error.validation.attachments.lockedAfterSubmission", example.errorDeleteFromAccepted);
            Assert.IsNull(example.errorDeleteFromRejected);
            Assert.AreEqual(RequirementStatus.INCOMPLETE.ToString(), example.proofAfterNewUpload.ToString());
            Assert.AreEqual(RequirementStatus.SUBMITTED.ToString(), example.proofAfterSecondFinish.ToString());
            Assert.AreEqual("error.validation.signing.attachmentsNotReleased", example.errorSignBeforeRelease);
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.proofAfterAccept.ToString());
            Assert.IsNull(example.errorSignAfterRelease);
        }
    }
}
