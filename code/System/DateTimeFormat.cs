// namespace: System
// kind: class
// source: dump.cs lines 48148-48218

internal static class DateTimeFormat // TypeDefIndex: 225
{
	// Fields
	internal static readonly TimeSpan NullOffset; // 0x0
	internal static char[] allStandardFormats; // 0x8
	internal static string[] fixedNumberFormats; // 0x10

	// Methods

	// RVA: 0x21F2CB4 Offset: 0x21F2CB4 VA: 0x21F2CB4
	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len) { }

	// RVA: 0x21F2D34 Offset: 0x21F2D34 VA: 0x21F2D34
	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len, bool overrideLengthLimit) { }

	// RVA: 0x21F2E10 Offset: 0x21F2E10 VA: 0x21F2E10
	private static void HebrewFormatDigits(StringBuilder outputBuffer, int digits) { }

	// RVA: 0x21F2E9C Offset: 0x21F2E9C VA: 0x21F2E9C
	internal static int ParseRepeatPattern(string format, int pos, char patternChar) { }

	// RVA: 0x21F2F10 Offset: 0x21F2F10 VA: 0x21F2F10
	private static string FormatDayOfWeek(int dayOfWeek, int repeat, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F2F48 Offset: 0x21F2F48 VA: 0x21F2F48
	private static string FormatMonth(int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F2F80 Offset: 0x21F2F80 VA: 0x21F2F80
	private static string FormatHebrewMonthName(DateTime time, int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F3044 Offset: 0x21F3044 VA: 0x21F3044
	internal static int ParseQuoteString(string format, int pos, StringBuilder result) { }

	// RVA: 0x21F320C Offset: 0x21F320C VA: 0x21F320C
	internal static int ParseNextChar(string format, int pos) { }

	// RVA: 0x21F324C Offset: 0x21F324C VA: 0x21F324C
	private static bool IsUseGenitiveForm(string format, int index, int tokenLen, char patternToMatch) { }

	// RVA: 0x21F338C Offset: 0x21F338C VA: 0x21F338C
	private static string FormatCustomized(DateTime dateTime, string format, DateTimeFormatInfo dtfi, TimeSpan offset) { }

	// RVA: 0x21F4134 Offset: 0x21F4134 VA: 0x21F4134
	private static void FormatCustomizedTimeZone(DateTime dateTime, TimeSpan offset, string format, int tokenLen, bool timeOnly, StringBuilder result) { }

	// RVA: 0x21F4470 Offset: 0x21F4470 VA: 0x21F4470
	private static void FormatCustomizedRoundripTimeZone(DateTime dateTime, TimeSpan offset, StringBuilder result) { }

	// RVA: 0x21F46A0 Offset: 0x21F46A0 VA: 0x21F46A0
	internal static string GetRealFormat(string format, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F494C Offset: 0x21F494C VA: 0x21F494C
	private static string ExpandPredefinedFormat(string format, ref DateTime dateTime, ref DateTimeFormatInfo dtfi, ref TimeSpan offset) { }

	// RVA: 0x21F112C Offset: 0x21F112C VA: 0x21F112C
	internal static string Format(DateTime dateTime, string format, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F4CFC Offset: 0x21F4CFC VA: 0x21F4CFC
	internal static string Format(DateTime dateTime, string format, DateTimeFormatInfo dtfi, TimeSpan offset) { }

	// RVA: 0x21F4CF8 Offset: 0x21F4CF8 VA: 0x21F4CF8
	internal static void InvalidFormatForLocal(string format, DateTime dateTime) { }

	// RVA: 0x21F469C Offset: 0x21F469C VA: 0x21F469C
	internal static void InvalidFormatForUtc(string format, DateTime dateTime) { }

	// RVA: 0x21F4F30 Offset: 0x21F4F30 VA: 0x21F4F30
	private static void .cctor() { }
}

// Namespace: System
