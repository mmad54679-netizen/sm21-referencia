// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 379107-379208

internal static class DateTimeUtils // TypeDefIndex: 6796
{
	// Fields
	internal static readonly long InitialJavaScriptDateTicks; // 0x0
	private static readonly int[] DaysToMonth365; // 0x8
	private static readonly int[] DaysToMonth366; // 0x10

	// Methods

	// RVA: 0x201001C Offset: 0x201001C VA: 0x201001C
	private static void .cctor() { }

	[ExtensionAttribute] // RVA: 0xE1AD38 Offset: 0xE1AD38 VA: 0xE1AD38
	// RVA: 0x20100EC Offset: 0x20100EC VA: 0x20100EC
	public static TimeSpan GetUtcOffset(DateTime d) { }

	// RVA: 0x2010120 Offset: 0x2010120 VA: 0x2010120
	public static XmlDateTimeSerializationMode ToSerializationMode(DateTimeKind kind) { }

	// RVA: 0x20102AC Offset: 0x20102AC VA: 0x20102AC
	internal static DateTime EnsureDateTime(DateTime value, DateTimeZoneHandling timeZone) { }

	// RVA: 0x20103E0 Offset: 0x20103E0 VA: 0x20103E0
	private static DateTime SwitchToLocalTime(DateTime value) { }

	// RVA: 0x2010460 Offset: 0x2010460 VA: 0x2010460
	private static DateTime SwitchToUtcTime(DateTime value) { }

	// RVA: 0x20104E0 Offset: 0x20104E0 VA: 0x20104E0
	private static long ToUniversalTicks(DateTime dateTime, TimeSpan offset) { }

	// RVA: 0x2010600 Offset: 0x2010600 VA: 0x2010600
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset) { }

	// RVA: 0x2010678 Offset: 0x2010678 VA: 0x2010678
	private static long UniversialTicksToJavaScriptTicks(long universialTicks) { }

	// RVA: 0x2010704 Offset: 0x2010704 VA: 0x2010704
	internal static DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks) { }

	// RVA: 0x201079C Offset: 0x201079C VA: 0x201079C
	internal static bool TryParseDateTimeIso(StringReference text, DateTimeZoneHandling dateTimeZoneHandling, out DateTime dt) { }

	// RVA: 0x2010BF4 Offset: 0x2010BF4 VA: 0x2010BF4
	internal static bool TryParseDateTimeOffsetIso(StringReference text, out DateTimeOffset dt) { }

	// RVA: 0x2010B68 Offset: 0x2010B68 VA: 0x2010B68
	private static DateTime CreateDateTime(DateTimeParser dateTimeParser) { }

	// RVA: 0x2010DA8 Offset: 0x2010DA8 VA: 0x2010DA8
	internal static bool TryParseDateTime(StringReference s, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt) { }

	// RVA: 0x201142C Offset: 0x201142C VA: 0x201142C
	internal static bool TryParseDateTime(string s, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt) { }

	// RVA: 0x20116EC Offset: 0x20116EC VA: 0x20116EC
	internal static bool TryParseDateTimeOffset(StringReference s, string dateFormatString, CultureInfo culture, out DateTimeOffset dt) { }

	// RVA: 0x2011B24 Offset: 0x2011B24 VA: 0x2011B24
	internal static bool TryParseDateTimeOffset(string s, string dateFormatString, CultureInfo culture, out DateTimeOffset dt) { }

	// RVA: 0x2011DD8 Offset: 0x2011DD8 VA: 0x2011DD8
	private static bool TryParseMicrosoftDate(StringReference text, out long ticks, out TimeSpan offset, out DateTimeKind kind) { }

	// RVA: 0x20111A4 Offset: 0x20111A4 VA: 0x20111A4
	private static bool TryParseDateTimeMicrosoft(StringReference text, DateTimeZoneHandling dateTimeZoneHandling, out DateTime dt) { }

	// RVA: 0x2011338 Offset: 0x2011338 VA: 0x2011338
	private static bool TryParseDateTimeExact(string text, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt) { }

	// RVA: 0x2011910 Offset: 0x2011910 VA: 0x2011910
	private static bool TryParseDateTimeOffsetMicrosoft(StringReference text, out DateTimeOffset dt) { }

	// RVA: 0x2011A64 Offset: 0x2011A64 VA: 0x2011A64
	private static bool TryParseDateTimeOffsetExact(string text, string dateFormatString, CultureInfo culture, out DateTimeOffset dt) { }

	// RVA: 0x2011FE0 Offset: 0x2011FE0 VA: 0x2011FE0
	private static bool TryReadOffset(StringReference offsetText, int startIndex, out TimeSpan offset) { }

	// RVA: 0x2012168 Offset: 0x2012168 VA: 0x2012168
	internal static void WriteDateTimeString(TextWriter writer, DateTime value, DateFormatHandling format, string formatString, CultureInfo culture) { }

	// RVA: 0x20122AC Offset: 0x20122AC VA: 0x20122AC
	internal static int WriteDateTimeString(char[] chars, int start, DateTime value, Nullable<TimeSpan> offset, DateTimeKind kind, DateFormatHandling format) { }

	// RVA: 0x2012774 Offset: 0x2012774 VA: 0x2012774
	internal static int WriteDefaultIsoDate(char[] chars, int start, DateTime dt) { }

	// RVA: 0x2012C7C Offset: 0x2012C7C VA: 0x2012C7C
	private static void CopyIntToCharArray(char[] chars, int start, int value, int digits) { }

	// RVA: 0x20125D8 Offset: 0x20125D8 VA: 0x20125D8
	internal static int WriteDateTimeOffset(char[] chars, int start, TimeSpan offset, DateFormatHandling format) { }

	// RVA: 0x2012CF0 Offset: 0x2012CF0 VA: 0x2012CF0
	internal static void WriteDateTimeOffsetString(TextWriter writer, DateTimeOffset value, DateFormatHandling format, string formatString, CultureInfo culture) { }

	// RVA: 0x2012A30 Offset: 0x2012A30 VA: 0x2012A30
	private static void GetDateValues(DateTime td, out int year, out int month, out int day) { }
}

// Namespace: Newtonsoft.Json.Utilities
