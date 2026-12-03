using System;

namespace OneSpanSign.Sdk
{
    public class AccountSystemSettingProperties
    {
        private Nullable<int> _senderLoginMaxFailedAttempts;
        private Nullable<int> _loginSessionTimeout;
        private Nullable<int> _sessionTimeoutWarning;
        private Nullable<bool> _orderLastNameFirstName;
        private string _signingDateDefaultFormat;
        private Nullable<bool> _signingDateAllowSenderChange;
        private Nullable<bool> _signingDateAllowCustomPattern;
        private Nullable<int> _expiryWarningDays;
        private Nullable<int> _expiryWarningDaysDefault;

        public Nullable<int> SenderLoginMaxFailedAttempts
        {
            get
            {
                return _senderLoginMaxFailedAttempts;
            }
            set
            {
                _senderLoginMaxFailedAttempts = value;
            }
        }
        
        public Nullable<int> LoginSessionTimeout
        {
            get
            {
                return _loginSessionTimeout;
            }
            set
            {
                _loginSessionTimeout = value;
            }
        }
        
        public Nullable<int> SessionTimeoutWarning
        {
            get
            {
                return _sessionTimeoutWarning;
            }
            set
            {
                _sessionTimeoutWarning = value;
            }
        }
        
        public Nullable<Boolean> OrderLastNameFirstName
        {
            get
            {
                return _orderLastNameFirstName;
            }
            set
            {
                _orderLastNameFirstName = value;
            }
        }

        public string SigningDateDefaultFormat
        {
            get
            {
                return _signingDateDefaultFormat;
            }
            set
            {
                _signingDateDefaultFormat = value;
            }
        }

        public Nullable<Boolean> SigningDateAllowSenderChange
        {
            get
            {
                return _signingDateAllowSenderChange;
            }
            set
            {
                _signingDateAllowSenderChange = value;
            }
        }

        public Nullable<Boolean> SigningDateAllowCustomPattern
        {
            get
            {
                return _signingDateAllowCustomPattern;
            }
            set
            {
                _signingDateAllowCustomPattern = value;
            }
        }

        /// <summary>
        /// The number of days before the expiry date on which the signers of a transaction get the
        /// expiry warning, 1 to 10. 1 means the day before the expiry date. The server refuses a value
        /// outside 1 to 10 with errors.validation.systemSettings.invalid_expiryWarningDays, and refuses
        /// a change when the Organization locks the setting. Null when the server does not send the
        /// setting; a null is not sent, so a save without it keeps the value. The server stores the
        /// value only if it differs from the value that applies, so a save that sends the value that
        /// applies (for example the value of a GET) stores nothing. If the account has its own value,
        /// a save that sends the <see cref="ExpiryWarningDaysDefault"/> value removes it, and the
        /// account then follows the default again (outside the Admin Console, an account in an
        /// Organization uses the environment default).
        /// </summary>
        public Nullable<int> ExpiryWarningDays
        {
            get
            {
                return _expiryWarningDays;
            }
            set
            {
                _expiryWarningDays = value;
            }
        }

        /// <summary>
        /// The value of <see cref="ExpiryWarningDays"/> without the account's own value. The server
        /// computes it, so the SDK reads it and never sends it. Null when the server does not send the
        /// setting.
        /// </summary>
        public Nullable<int> ExpiryWarningDaysDefault
        {
            get
            {
                return _expiryWarningDaysDefault;
            }
            set
            {
                _expiryWarningDaysDefault = value;
            }
        }

        public bool ShouldSerializeExpiryWarningDaysDefault()
        {
            return false;
        }
    }
}