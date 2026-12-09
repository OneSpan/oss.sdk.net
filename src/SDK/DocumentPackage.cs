using System;
using System.Collections.Generic;
using System.Globalization;

namespace OneSpanSign.Sdk
{
    public class DocumentPackage
    {

        public DocumentPackage(PackageId id, string packageName, bool autocomplete, IList<Signer> signers, IList<Signer> placeholders, IList<Document> documents)
        {
            Id = id;
            Name = packageName;
            Autocomplete = autocomplete;
            Signers = signers;
            Documents = documents;
            Placeholders = placeholders;
            Status = DocumentPackageStatus.DRAFT;
        }

        public PackageId Id
        {
            get;
            set;
        }

        public DocumentPackageStatus Status
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;
        }

        public bool Autocomplete
        {
            get;
            set;
        }

        private IList<Signer> signers = new List<Signer>();
        public IList<Signer> Signers
        {
            get{ return signers;}
            set{ signers = value;}
        }

        public Signer GetSigner(string email) 
        {
            foreach(Signer signer in Signers) 
            {
                if(string.Equals(signer.Email, email, StringComparison.OrdinalIgnoreCase)) 
                {
                    return signer;
                }
            }
            return null;
        }

        private IList<FieldCondition> conditions = new List<FieldCondition> ();
        public IList<FieldCondition> Conditions 
        {
            get { return conditions; }
            set { conditions = value; }
        }

        public IList<Signer> Placeholders
        {
            get;
            private set;
        }

        public Signer GetPlaceholder(string id) 
        {
            foreach(Signer signer in Placeholders) 
            {
                if(signer.Id.Equals(id)) 
                {
                    return signer;
                }
            }
            return null;
        }

        public IList<Document> Documents
        {
            get;
            private set;
        }

        public Document GetDocument(string name) 
        {
            foreach(Document document in Documents) 
            {
                if(string.Equals(document.Name, name))
                {
                    return document;
                }
            }
            return null;
        }

        public string Description
        {
            get;
            set;
        }

        public CultureInfo Language
        {
            get;
            set;
        }

        private Nullable<DateTime> expiryDate;

        public Nullable<DateTime> ExpiryDate
        {
            get
            {
                return expiryDate;
            }
            set
            {
                expiryDate = value;
                ExpiryDateWithOffset = null;
            }
        }

        /// <summary>
        /// The expiration date with the UTC offset of the transaction time zone, e.g. 2026-10-10T19:28:47+03:30.
        /// </summary>
        /// <remarks>
        /// Only set when the package was retrieved with
        /// <see cref="Builder.PackageRetrievalOptionsBuilder.WithTransactionTimezone"/> or
        /// <see cref="Builder.PackageListOptionsBuilder.WithTransactionTimezone"/>; otherwise null, and
        /// <see cref="ExpiryDate"/> should be used. Also null when the transaction time zone has no offset from UTC at
        /// the expiration date (e.g. UTC), because the server then returns the date with "Z".
        /// Setting <see cref="ExpiryDate"/> clears it.
        /// </remarks>
        public Nullable<DateTimeOffset> ExpiryDateWithOffset
        {
            get;
            set;
        }

        public Nullable<DateTime> UpdatedDate
        {
            get;
            set;
        }

        public Nullable<DateTime> CreatedDate
        {
            get;
            set;
        }

        public string EmailMessage
        {
            get;
            set;
        }

        public DocumentPackageSettings Settings
        {
            get;
            set;
        }

        public SenderInfo SenderInfo
        {
            get;
            set;
        }

        public DocumentPackageAttributes Attributes
        {
            get;
            set;
		}

        public IList<Message> Messages
        {
            get;
            set;
        }

        public Nullable<Boolean> Notarized
        {
            get;
            set;
        }

        public string NotaryRoleId
        {
            get;
            set;
        }

        public bool Trashed
        {
            get;
            set;
        }

        public Visibility Visibility
        {
            get;
            set;
        }

        public string TimezoneId
        {
            get;
            set;
        }
        
        private IList<SystemAlert> alerts = new List<SystemAlert> ();
        public IList<SystemAlert> Alerts 
        {
            get { return alerts; }
            set { alerts = value; }
        }
    }
}