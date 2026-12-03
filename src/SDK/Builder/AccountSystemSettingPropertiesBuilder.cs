using System;

namespace OneSpanSign.Sdk
{
    public class AccountSystemSettingPropertiesBuilder
    {
        private Nullable<int> _senderLoginMaxFailedAttempts;
        private Nullable<int> _loginSessionTimeout;
        private Nullable<int> _sessionTimeoutWarning;
        private Nullable<bool> _orderLastNameFirstName;
        private string _signingDateDefaultFormat;
        private Nullable<bool> _signingDateAllowSenderChange;
        private Nullable<bool> _signingDateAllowCustomPattern;
        private Nullable<int> _expiryWarningDays;

        private AccountSystemSettingPropertiesBuilder()
        {
        }

        public static AccountSystemSettingPropertiesBuilder NewAccountSystemSettingPropertiesBuilder()
        {
            return new AccountSystemSettingPropertiesBuilder();
        }
        
        public AccountSystemSettingPropertiesBuilder WithSenderLoginMaxFailedAttempts(int senderLoginMaxFailedAttempts)
        {
            this._senderLoginMaxFailedAttempts = senderLoginMaxFailedAttempts;
            return this;
        }
        
        public AccountSystemSettingPropertiesBuilder WithLoginSessionTimeout(int loginSessionTimeout)
        {
            this._loginSessionTimeout = loginSessionTimeout;
            return this;
        }
        
        public AccountSystemSettingPropertiesBuilder WithSessionTimeoutWarning(int sessionTimeoutWarning)
        {
            this._sessionTimeoutWarning = sessionTimeoutWarning;
            return this;
        }

        public AccountSystemSettingPropertiesBuilder WithOrderLastNameFirstName(Boolean orderLastNameFirstName)
        {
            this._orderLastNameFirstName = orderLastNameFirstName;
            return this;
        }

        public AccountSystemSettingPropertiesBuilder WithSigningDateDefaultFormat(string signingDateDefaultFormat)
        {
            this._signingDateDefaultFormat = signingDateDefaultFormat;
            return this;
        }

        public AccountSystemSettingPropertiesBuilder WithSigningDateAllowSenderChange(Boolean signingDateAllowSenderChange)
        {
            this._signingDateAllowSenderChange = signingDateAllowSenderChange;
            return this;
        }

        public AccountSystemSettingPropertiesBuilder WithSigningDateAllowCustomPattern(Boolean signingDateAllowCustomPattern)
        {
            this._signingDateAllowCustomPattern = signingDateAllowCustomPattern;
            return this;
        }

        /// <summary>
        /// Sets the number of days before the expiry date on which the signers get the expiry warning,
        /// 1 to 10. The server refuses a value outside 1 to 10 with
        /// errors.validation.systemSettings.invalid_expiryWarningDays. The server stores the value
        /// only if it differs from the value that applies. If the account has its own value, a save
        /// that sends the <see cref="AccountSystemSettingProperties.ExpiryWarningDaysDefault"/> value
        /// removes it, and the account then follows the default again (outside the Admin Console, an
        /// account in an Organization uses the environment default).
        /// </summary>
        /// <param name="expiryWarningDays">the number of days, 1 to 10</param>
        /// <returns>the builder itself</returns>
        public AccountSystemSettingPropertiesBuilder WithExpiryWarningDays(int expiryWarningDays)
        {
            this._expiryWarningDays = expiryWarningDays;
            return this;
        }

        public AccountSystemSettingProperties Build()
        {
            AccountSystemSettingProperties result = new AccountSystemSettingProperties();
            result.SenderLoginMaxFailedAttempts = _senderLoginMaxFailedAttempts;
            result.LoginSessionTimeout = _loginSessionTimeout;
            result.SessionTimeoutWarning = _sessionTimeoutWarning;
            result.OrderLastNameFirstName = _orderLastNameFirstName;
            result.SigningDateDefaultFormat = _signingDateDefaultFormat;
            result.SigningDateAllowSenderChange = _signingDateAllowSenderChange;
            result.SigningDateAllowCustomPattern = _signingDateAllowCustomPattern;
            result.ExpiryWarningDays = _expiryWarningDays;
            return result;
        }
    }
}