using System.Linq;
using NUnit.Framework;
using OneSpanSign.Sdk;

namespace SDK.Examples
{
    [TestFixture]
    public class FlexibleAttachmentFlowCallbackExampleTest
    {
        [Test]
        public void VerifyResult()
        {
            FlexibleAttachmentFlowCallbackExample example = new FlexibleAttachmentFlowCallbackExample();
            // Needs a callback server, and is skipped without one. Where the notification service handles callbacks, the
            // account needs the release flags saveCallbackConfigToNotificationService and newNotificationService off.
            if (string.IsNullOrEmpty(example.callbackUrl))
            {
                Assert.Ignore("FAF_CALLBACK_URL is not set");
            }
            example.Run();

            foreach (NotificationEvent expected in new[] { NotificationEvent.ATTACHMENTS_SUBMITTED, NotificationEvent.ATTACHMENTS_REVIEW_REQUIRED,
                NotificationEvent.ATTACHMENT_ACCEPTED, NotificationEvent.ATTACHMENT_REJECTED, NotificationEvent.ATTACHMENTS_RELEASED })
            {
                Assert.IsTrue(example.registeredEvents.Exists(e => e.ToString() == expected.ToString()), expected.ToString());
            }
        }
    }
}
