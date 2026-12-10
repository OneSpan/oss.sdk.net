using System.Collections.Generic;

namespace OneSpanSign.Sdk
{
    /// <summary>
    /// A callback of the account.
    /// </summary>
    /// <remarks>
    /// <para>Secrets are never returned: the key, the OAuth client secret, and the values of custom headers and OAuth
    /// parameters. Header and parameter names are returned.</para>
    /// </remarks>
    public class CallbackConfiguration
    {
        public long Id { get; set; }

        public string Url { get; set; }

        public string AuthType { get; set; }

        public List<NotificationEvent> Events { get; set; }

        public List<string> CustomHeaderNames { get; set; }

        public CallbackOAuthSettings OAuth { get; set; }

        public bool MtlsEnabled { get; set; }

        public bool Enabled { get; set; }
    }
}
