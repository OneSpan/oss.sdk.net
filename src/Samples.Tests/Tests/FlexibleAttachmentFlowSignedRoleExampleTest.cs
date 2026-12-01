using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowSignedRoleExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowSignedRoleExample example = new FlexibleAttachmentFlowSignedRoleExample();
            example.Run();

            Assert.AreEqual("error.validation.attachment.roleAlreadySigned", example.errorRequireAttachmentOfSignedRole);
        }
    }
}
