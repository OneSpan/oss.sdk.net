using System;
using System.Collections.Generic;

namespace OneSpanSign.Sdk.Builder
{
    /// <summary>
    /// Builds the options sent when retrieving a single package.
    /// </summary>
    public class PackageRetrievalOptionsBuilder
    {
        private Nullable<bool> rawSignatureCapture;
        private readonly ISet<DocumentPackageRequestExtension> extensions = new HashSet<DocumentPackageRequestExtension>();
        private Nullable<bool> useTransactionTimezone;

        private PackageRetrievalOptionsBuilder()
        {
        }

        /// <summary>
        /// Creates a new package retrieval options builder.
        /// </summary>
        public static PackageRetrievalOptionsBuilder NewPackageRetrievalOptions()
        {
            return new PackageRetrievalOptionsBuilder();
        }

        public PackageRetrievalOptionsBuilder WithRawSignatureCapture()
        {
            rawSignatureCapture = true;
            return this;
        }

        /// <summary>
        /// Adds extensions, such as <see cref="DocumentPackageRequestExtension.ALERTS"/>, to the returned package.
        /// </summary>
        public PackageRetrievalOptionsBuilder WithExtensions(params DocumentPackageRequestExtension[] extensions)
        {
            foreach (DocumentPackageRequestExtension extension in extensions)
            {
                this.extensions.Add(extension);
            }
            return this;
        }

        /// <summary>
        /// Returns the expiration date in the transaction time zone, see
        /// <see cref="DocumentPackage.ExpiryDateWithOffset"/>.
        /// </summary>
        public PackageRetrievalOptionsBuilder WithTransactionTimezone()
        {
            useTransactionTimezone = true;
            return this;
        }

        public PackageRetrievalOptions Build()
        {
            PackageRetrievalOptions options = new PackageRetrievalOptions();
            options.RawSignatureCapture = rawSignatureCapture;
            options.Extensions = extensions;
            options.UseTransactionTimezone = useTransactionTimezone;
            return options;
        }
    }
}
