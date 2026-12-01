using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    /// <summary>
    /// The before-signing Task Orders apply to eSigning only: a Virtual Room package gets UPLOAD_AFTER_SIGNING when it is
    /// sent. The Virtual Room host must be a recipient with an account, so the example invites a sender to host it and
    /// deletes the sender at the end. An account with no free sender seat cannot invite one: hostInvited stays false.
    /// </summary>
    public class FlexibleAttachmentFlowVirtualRoomExample : FlexibleAttachmentFlowSample
    {
        public const string SIGNER_ID = "signerId";
        public const string HOST_ID = "hostId";
        public const string PASSPORT = "Passport";

        public bool hostInvited;
        public AttachmentFlow? attachmentFlowBeforeSend, attachmentFlowAfterSend;

        public static void Main(string[] args)
        {
            new FlexibleAttachmentFlowVirtualRoomExample().Run();
        }

        override public void Execute()
        {
            string hostEmail = GetRandomEmail();
            Sender host;
            try
            {
                host = ossClient.AccountService.InviteUser(AccountMemberBuilder.NewAccountMember(hostEmail)
                    .WithFirstName("Virtual Room")
                    .WithLastName("Host")
                    .WithCompany("OneSpan")
                    .WithTitle("Host")
                    .Build());
            }
            catch (OssServerException e) when (e.ServerError.MessageKey == "error.payment.usersExceeded")
            {
                return;
            }
            hostInvited = true;
            try
            {
                packageId = ossClient.CreatePackage(NewPackage(AttachmentFlow.APPROVAL_REQUIRED_BEFORE_SIGNING,
                    NewSigner(email1, SIGNER_ID, RequiredAttachment(PASSPORT)),
                    NewSigner(hostEmail, HOST_ID)));
                ossClient.VirtualRoomService.SetVirtualRoom(packageId, VirtualRoomBuilder.NewVirtualRoom()
                    .WithHostUid(HOST_ID)
                    .WithVideo(false)
                    .WithVideoRecording(false)
                    .WithStartDateTime(DateTime.Now.AddHours(1))
                    .Build());
                attachmentFlowBeforeSend = ossClient.GetPackage(packageId).Settings.AttachmentFlow;

                ossClient.SendPackage(packageId);
                attachmentFlowAfterSend = ossClient.GetPackage(packageId).Settings.AttachmentFlow;
            }
            finally
            {
                if (packageId != null)
                {
                    ossClient.PackageService.DeletePackage(packageId);
                }
                ossClient.AccountService.DeleteSender(host.Id);
            }
        }
    }
}
