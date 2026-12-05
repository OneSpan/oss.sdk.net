using System;

namespace OneSpanSign.Sdk.Builder
{
    /// <summary>
    /// Builds the options sent when retrieving a page of packages or templates.
    /// </summary>
    public class PackageListOptionsBuilder
    {
        private bool templates;
        private string status;
        private Visibility visibility;
        private Nullable<DateTime> startDate;
        private Nullable<DateTime> endDate;
        private Nullable<bool> useTransactionTimezone;

        private PackageListOptionsBuilder()
        {
        }

        /// <summary>
        /// Creates a new package list options builder.
        /// </summary>
        public static PackageListOptionsBuilder NewPackageListOptions()
        {
            return new PackageListOptionsBuilder();
        }

        /// <summary>
        /// Lists templates instead of packages.
        /// </summary>
        public PackageListOptionsBuilder ForTemplates()
        {
            templates = true;
            return this;
        }

        /// <summary>
        /// Lists only the packages matching this value, sent as is in the query parameter. Ignored when listing
        /// templates.
        /// </summary>
        /// <remarks>
        /// Accepts a package status such as "SENT", "ARCHIVAL_PENDING", "ARCHIVAL_VALIDATING", "ARCHIVAL_COMPLETED" or
        /// "ARCHIVAL_INTERVENTION_REQUIRED", or one of "inbox", "trashed" and "overview". "DRAFT" also returns
        /// declined, expired and opted out packages. The server ignores an unknown value and then returns all the
        /// packages.
        /// </remarks>
        /// <param name="status">The status, not null.</param>
        public PackageListOptionsBuilder WithStatus(string status)
        {
            if (status == null)
            {
                throw new ArgumentNullException("status");
            }
            this.status = status;
            return this;
        }

        /// <summary>
        /// Lists only the packages with this status, sent as the deprecated
        /// <see cref="Services.PackageService.GetPackages(DocumentPackageStatus, PageRequest)"/> sends it. Ignored when
        /// listing templates.
        /// </summary>
        /// <param name="status">The status, not null.</param>
        public PackageListOptionsBuilder WithStatus(DocumentPackageStatus status)
        {
            if (ReferenceEquals(status, null))
            {
                throw new ArgumentNullException("status");
            }
            return WithStatus(new PackageStatusConverter(status).ToAPIPackageStatus());
        }

        /// <summary>
        /// Only applies when listing templates. <see cref="Visibility.ACCOUNT"/> also returns the templates shared
        /// with the account; <see cref="Visibility.SENDER"/> returns only the owner's templates.
        /// </summary>
        public PackageListOptionsBuilder WithVisibility(Visibility visibility)
        {
            this.visibility = visibility;
            return this;
        }

        /// <summary>
        /// Lists only the packages whose update date is within the range. Both dates are included and either may be
        /// null for an open range.
        /// </summary>
        /// <remarks>
        /// The server compares whole days in UTC: the start date counts from the beginning of its UTC day and the end
        /// date up to the end of its UTC day, so the time of day is ignored.
        /// </remarks>
        public PackageListOptionsBuilder WithDateRange(Nullable<DateTime> startDate, Nullable<DateTime> endDate)
        {
            this.startDate = startDate;
            this.endDate = endDate;
            return this;
        }

        /// <summary>
        /// Returns the expiration dates in the transaction time zone, see
        /// <see cref="DocumentPackage.ExpiryDateWithOffset"/>.
        /// </summary>
        public PackageListOptionsBuilder WithTransactionTimezone()
        {
            useTransactionTimezone = true;
            return this;
        }

        public PackageListOptions Build()
        {
            PackageListOptions options = new PackageListOptions();
            options.Templates = templates;
            options.Status = status;
            options.Visibility = visibility;
            options.StartDate = startDate;
            options.EndDate = endDate;
            options.UseTransactionTimezone = useTransactionTimezone;
            return options;
        }
    }
}
