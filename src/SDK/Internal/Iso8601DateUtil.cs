using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace OneSpanSign.Sdk.Internal
{
    /// <summary>
    /// For internal use. Reads and writes the ISO 8601 dates exchanged with the server.
    /// </summary>
    internal static class Iso8601DateUtil
    {
        private static readonly Regex OffsetSuffix = new Regex(@"[+-]\d{2}:\d{2}$");

        /// <summary>
        /// Returns the date as written by the JSON serializer with DateTimeZoneHandling.Utc, e.g. 2026-10-10T15:58:47Z.
        /// A date of unspecified kind is taken as UTC.
        /// </summary>
        internal static string ToUtcString(DateTime? date)
        {
            if (!date.HasValue)
            {
                return null;
            }

            DateTime utc;
            switch (date.Value.Kind)
            {
                case DateTimeKind.Local:
                    utc = date.Value.ToUniversalTime();
                    break;
                case DateTimeKind.Unspecified:
                    utc = DateTime.SpecifyKind(date.Value, DateTimeKind.Utc);
                    break;
                default:
                    utc = date.Value;
                    break;
            }

            return utc.ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Returns the date in UTC. A value without a zone is taken as UTC.
        /// </summary>
        /// <exception cref="FormatException">If the value is not a date.</exception>
        internal static DateTime? ParseUtc(string value)
        {
            if (value == null)
            {
                return null;
            }

            return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal).UtcDateTime;
        }

        /// <summary>
        /// Returns the date with its UTC offset when the value carries an explicit offset (e.g. "+03:30"),
        /// or null when it is in UTC ("Z") or has no zone at all.
        /// </summary>
        internal static DateTimeOffset? ParseWithOffset(string value)
        {
            if (value == null || !OffsetSuffix.IsMatch(value))
            {
                return null;
            }

            DateTimeOffset result;
            return DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)
                ? result
                : (DateTimeOffset?) null;
        }
    }
}
