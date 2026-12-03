using System;
using Newtonsoft.Json;

namespace OneSpanSign.API
{
    internal class AccountSystemSettingProperties
    {
        [JsonProperty("senderLoginMaxFailedAttempts")]
        public Nullable<int> SenderLoginMaxFailedAttempts
        {
            get; set;
        }
        
        [JsonProperty("loginSessionTimeout")]
        public Nullable<int> LoginSessionTimeout
        {
            get; set;
        }

        [JsonProperty("sessionTimeoutWarning")]
        public Nullable<int> SessionTimeoutWarning
        {
            get; set;
        }
        [JsonProperty("orderLastNameFirstName")]
        public Nullable<bool> OrderLastNameFirstName
        {
            get; set;
        }

        [JsonProperty("signingDateDefaultFormat")]
        public string SigningDateDefaultFormat
        {
            get; set;
        }

        [JsonProperty("signingDateAllowSenderChange")]
        public Nullable<bool> SigningDateAllowSenderChange
        {
            get; set;
        }

        [JsonProperty("signingDateAllowCustomPattern")]
        public Nullable<bool> SigningDateAllowCustomPattern
        {
            get; set;
        }

        [JsonProperty("expiryWarningDays")]
        public Nullable<int> ExpiryWarningDays
        {
            get; set;
        }

        [JsonProperty("expiryWarningDaysDefault")]
        public Nullable<int> ExpiryWarningDaysDefault
        {
            get; set;
        }

 
    }
}