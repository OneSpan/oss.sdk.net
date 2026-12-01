using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowReviewErrorsExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowReviewErrorsExample example = new FlexibleAttachmentFlowReviewErrorsExample();
            example.Run();

            Assert.AreEqual("error.validation.attachments.requiredFilesMissing", example.errorFinishWithoutFile);
            Assert.IsNull(example.errorFinishBySender);
            Assert.AreEqual(RequirementStatus.INCOMPLETE.ToString(), example.afterFinishBySender.ToString());
            Assert.AreEqual("error.validation.cannotChangeAttachmentStatus", example.errorSenderSetsSubmitted);
            Assert.AreEqual("error.conflict.attachments.outdatedDecision", example.errorOutdatedDecision);
            Assert.AreEqual(RequirementStatus.REJECTED.ToString(), example.afterOutdatedDecision.ToString());
            Assert.AreEqual("error.validation.attachments.alreadyReleased", example.errorRejectAfterRelease);
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.afterRejectAfterRelease.ToString());
        }
    }
}
