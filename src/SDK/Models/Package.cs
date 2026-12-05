//
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using OneSpanSign.Sdk.Internal;
namespace OneSpanSign.API
{
	
	internal class Package
	{
		
		// Fields
		private IList<Document> _documents = new List<Document>();
		private IList<Message> _messages = new List<Message>();
		private IList<Role> _roles = new List<Role>();
        private IList<FieldCondition> _conditions = new List<FieldCondition> ();
        private IList<SystemAlert> _alerts = new List<SystemAlert> ();

		
        internal Package(){
            Visibility = "ACCOUNT";
            Type = "PACKAGE";
        }
		// Accessors
		    
        [JsonProperty("autocomplete")]
        public Nullable<Boolean> Autocomplete
        {
            get; set;
        }
    
        [JsonProperty("completed")]
        public Nullable<DateTime> Completed
        {
            get; set;
        }
    
        [JsonProperty("consent")]
        public String Consent
        {
            get; set;
        }
    
        [JsonProperty("data")]
        public IDictionary<string, object> Data
        {
            get; set;
        }
    
        [JsonProperty("description")]
        public String Description
        {
            get; set;
        }
    
        [JsonProperty("documents")]
        public IList<Document> Documents
        {
            get
            {
                return _documents;
            }
        }
        public Package AddDocument(Document value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("Argument cannot be null");
            }
        
            _documents.Add(value);
            return this;
        }
    
        private Nullable<DateTime> _due;

        // JSON values are read and written by DueJson, which also keeps the offset sent by the server
        [JsonIgnore]
        public Nullable<DateTime> Due
        {
            get
            {
                return _due;
            }
            set
            {
                _due = value;
                DueWithOffset = null;
            }
        }

        /// <summary>
        /// The due date with the UTC offset returned by the server, or null when the server returned it without an
        /// explicit offset, e.g. in UTC with "Z".
        /// </summary>
        [JsonIgnore]
        public Nullable<DateTimeOffset> DueWithOffset
        {
            get; private set;
        }

        // Bound as a string so that the JSON reader does not parse the date and drop its offset.
        // It is written in UTC, as the serializer settings of OssClient write a DateTime.
        [JsonProperty("due")]
        private string DueJson
        {
            get
            {
                return Iso8601DateUtil.ToUtcString(_due);
            }
            set
            {
                Due = Iso8601DateUtil.ParseUtc(value);
                DueWithOffset = Iso8601DateUtil.ParseWithOffset(value);
            }
        }
    
        [JsonProperty("emailMessage")]
        public String EmailMessage
        {
            get; set;
        }
    
        [JsonProperty("id")]
        public String Id
        {
            get; set;
        }
    
        [JsonProperty("language")]
        public String Language
        {
            get; set;
        }

        [JsonProperty("limits")]
        public PackageArtifactsLimits Limits
        {
            get; set;
        }

        [JsonProperty("messages")]
        public IList<Message> Messages
        {
            get
            {
                return _messages;
            }
        }
        public Package AddMessage(Message value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("Argument cannot be null");
            }
        
            _messages.Add(value);
            return this;
        }
    	    
        [JsonProperty("name")]
        public String Name
        {
            get; set;
        }
    	    
        [JsonProperty("notarized")]
        public Nullable<Boolean> Notarized
        {
            get; set;
        }
    	    
        [JsonProperty("notaryRoleId")]
        public String NotaryRoleId
        {
            get; set;
        }
    
        [JsonProperty("roles")]
        public IList<Role> Roles
        {
            get
            {
                return _roles;
            }
        }
        public Package AddRole(Role value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("Argument cannot be null");
            }
        
            _roles.Add(value);
            return this;
        }

        [JsonProperty ("conditions")]
        public IList<FieldCondition> Conditions 
        {
            get 
            {
                return _conditions;
            }
        }
        public Package AddCondition (FieldCondition value)
        {
            if (value == null) 
            {
                throw new ArgumentNullException ("Argument cannot be null");
            }

            _conditions.Add (value);
            return this;
        }
    
        [JsonProperty("sender")]
        public Sender Sender
        {
            get; set;
        }
    
        [JsonProperty("settings")]
        public PackageSettings Settings
        {
            get; set;
        }
    
        [JsonProperty("signedDocumentDelivery")]
        public SignedDocumentDelivery SignedDocumentDelivery
        {
            get; set;
        }
     
        [JsonProperty("status")]
        public string Status
        {
            get; set;
        }
    
        [JsonProperty("trashed")]
        public Nullable<Boolean> Trashed
        {
            get; set;
        }
    
        [JsonProperty("type")]
        public string Type
        {
            get; set;
        }
    
        [JsonProperty("updated")]
        public Nullable<DateTime> Updated
        {
            get; set;
        }
    
        [JsonProperty("visibility")]
        public string Visibility
        {
            get; set;
        }

        [JsonProperty ("timezoneId")]
        public String TimezoneId
        {
            get; set;
        }
    
        [JsonProperty("created")]
        public Nullable<DateTime> Created
        {
            get; set;
        }

        [JsonProperty ("alerts")]
        public IList<SystemAlert> Alerts 
        {
            get 
            {
                return _alerts;
            }
        }
        public Package AddAlert (SystemAlert value)
        {
            if (value == null) 
            {
                throw new ArgumentNullException ("Argument cannot be null");
            }

            _alerts.Add (value);
            return this;
        }
	}
}