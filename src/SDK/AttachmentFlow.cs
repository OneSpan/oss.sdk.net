using System;

namespace OneSpanSign.Sdk
{
    /// <summary>
    /// The Task Order of a package: when signers upload their attachments, and whether the sender must accept them
    /// before anyone signs. A value other than UPLOAD_AFTER_SIGNING needs the Flexible Attachment Flow on the account.
    /// </summary>
    public enum AttachmentFlow
    {
        /// <summary>Signers sign, then upload their attachments.</summary>
        UPLOAD_AFTER_SIGNING,
        /// <summary>A signer uploads their required attachments and finishes their uploads before they can sign.
        /// There is no sender review.</summary>
        UPLOAD_BEFORE_SIGNING,
        /// <summary>Signers upload and submit their attachments, and the sender accepts or rejects each one.
        /// Signing opens when the sender has accepted every required attachment.</summary>
        APPROVAL_REQUIRED_BEFORE_SIGNING
    }

    internal static class AttachmentFlowUtility
    {
        /// <summary>The Task Order of an API value, or null when the value is null or unknown to this SDK version.</summary>
        internal static AttachmentFlow? FromApiValue(string apiValue)
        {
            if (apiValue == null)
            {
                return null;
            }
            foreach (string name in Enum.GetNames(typeof(AttachmentFlow)))
            {
                if (string.Equals(apiValue.Trim(), name, StringComparison.OrdinalIgnoreCase))
                {
                    return (AttachmentFlow)Enum.Parse(typeof(AttachmentFlow), name);
                }
            }
            return null;
        }
    }
}
