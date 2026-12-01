using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowOptionalAttachmentExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowOptionalAttachmentExample example = new FlexibleAttachmentFlowOptionalAttachmentExample();
            example.Run();

            Assert.AreEqual(RequirementStatus.SUBMITTED.ToString(), example.requiredAfterFinish.ToString());
            Assert.AreEqual(RequirementStatus.COMPLETE.ToString(), example.optionalAfterFinish.ToString());
        }
    }
}
