using System;
using NUnit.Framework;
using OneSpanSign.Sdk.Internal;

namespace SDK.Tests
{
    [TestFixture]
    public class Iso8601DateUtilTest
    {
        private static readonly DateTime ExpectedUtc = new DateTime(2026, 10, 10, 15, 58, 47, DateTimeKind.Utc);

        [Test]
        public void ParseUtcHonoursOffset()
        {
            DateTime? date = Iso8601DateUtil.ParseUtc("2026-10-10T19:28:47+03:30");

            Assert.AreEqual(ExpectedUtc, date);
            Assert.AreEqual(DateTimeKind.Utc, date.Value.Kind);
        }

        [Test]
        public void ParseUtcReadsUtcValues()
        {
            DateTime? date = Iso8601DateUtil.ParseUtc("2026-10-10T15:58:47Z");

            Assert.AreEqual(ExpectedUtc, date);
            Assert.AreEqual(DateTimeKind.Utc, date.Value.Kind);
        }

        [Test]
        public void ParseUtcTakesValuesWithoutZoneAsUtc()
        {
            Assert.AreEqual(ExpectedUtc, Iso8601DateUtil.ParseUtc("2026-10-10T15:58:47"));
        }

        [Test]
        public void ParseUtcReadsFractionalSeconds()
        {
            Assert.AreEqual(ExpectedUtc.AddMilliseconds(123), Iso8601DateUtil.ParseUtc("2026-10-10T15:58:47.123Z"));
        }

        [Test]
        public void ParseUtcReturnsNullForNull()
        {
            Assert.IsNull(Iso8601DateUtil.ParseUtc(null));
        }

        [Test]
        public void ParseUtcRejectsInvalidValue()
        {
            Assert.Throws<FormatException>(() => Iso8601DateUtil.ParseUtc("not a date"));
        }

        [Test]
        public void ParseWithOffsetKeepsOffset()
        {
            DateTimeOffset? date = Iso8601DateUtil.ParseWithOffset("2026-10-10T19:28:47+03:30");

            Assert.AreEqual(new DateTimeOffset(2026, 10, 10, 19, 28, 47, new TimeSpan(3, 30, 0)), date);
            Assert.AreEqual(new TimeSpan(3, 30, 0), date.Value.Offset);
        }

        [Test]
        public void ParseWithOffsetKeepsNegativeOffset()
        {
            DateTimeOffset? date = Iso8601DateUtil.ParseWithOffset("2026-11-02T12:32:42-05:00");

            Assert.AreEqual(new TimeSpan(-5, 0, 0), date.Value.Offset);
            Assert.AreEqual(new DateTime(2026, 11, 2, 17, 32, 42, DateTimeKind.Utc), date.Value.UtcDateTime);
        }

        [Test]
        public void ParseWithOffsetReturnsNullWithoutOffset()
        {
            Assert.IsNull(Iso8601DateUtil.ParseWithOffset("2026-10-10T15:58:47Z"));
            Assert.IsNull(Iso8601DateUtil.ParseWithOffset("2026-10-10T15:58:47"));
            Assert.IsNull(Iso8601DateUtil.ParseWithOffset(null));
        }

        [Test]
        public void ToUtcStringWritesUtcDate()
        {
            Assert.AreEqual("2026-10-10T15:58:47Z", Iso8601DateUtil.ToUtcString(ExpectedUtc));
            Assert.AreEqual("2026-10-10T15:58:47.123Z", Iso8601DateUtil.ToUtcString(ExpectedUtc.AddMilliseconds(123)));
        }

        [Test]
        public void ToUtcStringConvertsLocalDateAndTakesUnspecifiedDateAsUtc()
        {
            Assert.AreEqual("2026-10-10T15:58:47Z", Iso8601DateUtil.ToUtcString(ExpectedUtc.ToLocalTime()));
            Assert.AreEqual("2026-10-10T15:58:47Z",
                Iso8601DateUtil.ToUtcString(DateTime.SpecifyKind(ExpectedUtc, DateTimeKind.Unspecified)));
        }

        [Test]
        public void ToUtcStringReturnsNullForNull()
        {
            Assert.IsNull(Iso8601DateUtil.ToUtcString(null));
        }
    }
}
