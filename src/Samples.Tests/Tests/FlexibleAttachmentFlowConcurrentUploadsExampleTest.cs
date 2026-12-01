using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowConcurrentUploadsExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowConcurrentUploadsExample example = new FlexibleAttachmentFlowConcurrentUploadsExample();
            example.Run();

            // Each upload is saved (no error) or gets 409 resourceConflict.
            int saved = example.outcomes.Count(o => o == null);
            int conflicts = example.outcomes.Count(o => o == "error.conflict.resourceConflict");
            Assert.AreEqual(FlexibleAttachmentFlowConcurrentUploadsExample.UPLOADS, saved + conflicts, string.Join(",", example.outcomes));
            Assert.IsTrue(saved > 0, string.Join(",", example.outcomes));
            Assert.AreEqual(example.versionBefore + saved, example.versionAfter);
        }
    }
}
