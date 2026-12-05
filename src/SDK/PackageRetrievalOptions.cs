using System;
using System.Collections.Generic;

namespace OneSpanSign.Sdk
{
    /// <summary>
    /// Options sent when retrieving a single package. Options left unset are not sent.
    /// </summary>
    /// <seealso cref="Builder.PackageRetrievalOptionsBuilder"/>
    /// <seealso cref="OssClient.GetPackage(PackageId, PackageRetrievalOptions)"/>
    public class PackageRetrievalOptions
    {
        private ISet<DocumentPackageRequestExtension> extensions = new HashSet<DocumentPackageRequestExtension>();

        public Nullable<bool> RawSignatureCapture
        {
            get;
            set;
        }

        /// <summary>
        /// The extensions, such as <see cref="DocumentPackageRequestExtension.ALERTS"/>, added to the returned package.
        /// Never null.
        /// </summary>
        public ISet<DocumentPackageRequestExtension> Extensions
        {
            get
            {
                return new HashSet<DocumentPackageRequestExtension>(extensions);
            }
            set
            {
                extensions = value == null
                    ? new HashSet<DocumentPackageRequestExtension>()
                    : new HashSet<DocumentPackageRequestExtension>(value);
            }
        }

        /// <summary>
        /// When true, the expiration date is returned in the transaction time zone, see
        /// <see cref="DocumentPackage.ExpiryDateWithOffset"/>.
        /// </summary>
        public Nullable<bool> UseTransactionTimezone
        {
            get;
            set;
        }
    }
}
