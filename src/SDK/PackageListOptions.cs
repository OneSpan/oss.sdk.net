using System;

namespace OneSpanSign.Sdk
{
    /// <summary>
    /// Options sent when retrieving a page of packages or templates. Options left unset are not sent, and the server
    /// default applies.
    /// </summary>
    /// <remarks>
    /// The page bounds come from the <see cref="PageRequest"/>. To retrieve only some package fields, use
    /// <see cref="Services.PackageService.GetPackagesFields"/>.
    /// </remarks>
    /// <seealso cref="Builder.PackageListOptionsBuilder"/>
    /// <seealso cref="Services.PackageService.GetPackagesWithOptions"/>
    public class PackageListOptions
    {
        /// <summary>
        /// When true, templates are listed instead of packages.
        /// </summary>
        public bool Templates
        {
            get;
            set;
        }

        /// <summary>
        /// Ignored when listing templates.
        /// </summary>
        /// <seealso cref="Builder.PackageListOptionsBuilder.WithStatus(string)"/>
        public string Status
        {
            get;
            set;
        }

        /// <summary>
        /// Only applies when listing templates.
        /// </summary>
        public Visibility Visibility
        {
            get;
            set;
        }

        public Nullable<DateTime> StartDate
        {
            get;
            set;
        }

        public Nullable<DateTime> EndDate
        {
            get;
            set;
        }

        /// <summary>
        /// When true, expiration dates are returned in the transaction time zone, see
        /// <see cref="DocumentPackage.ExpiryDateWithOffset"/>.
        /// </summary>
        public Nullable<bool> UseTransactionTimezone
        {
            get;
            set;
        }
    }
}
