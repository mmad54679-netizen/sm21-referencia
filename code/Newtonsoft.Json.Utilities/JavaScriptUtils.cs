// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 380793-380828

internal static class JavaScriptUtils // TypeDefIndex: 6833
{
	// Fields
	internal static readonly bool[] SingleQuoteCharEscapeFlags; // 0x0
	internal static readonly bool[] DoubleQuoteCharEscapeFlags; // 0x8
	internal static readonly bool[] HtmlCharEscapeFlags; // 0x10

	// Methods

	// RVA: 0x2016F2C Offset: 0x2016F2C VA: 0x2016F2C
	private static void .cctor() { }

	// RVA: 0x20178D8 Offset: 0x20178D8 VA: 0x20178D8
	public static bool[] GetCharEscapeFlags(StringEscapeHandling stringEscapeHandling, char quoteChar) { }

	// RVA: 0x20179B4 Offset: 0x20179B4 VA: 0x20179B4
	public static bool ShouldEscapeJavaScriptString(string s, bool[] charEscapeFlags) { }

	[NullableContextAttribute] // RVA: 0xE1AFEC Offset: 0xE1AFEC VA: 0xE1AFEC
	// RVA: 0x2017A50 Offset: 0x2017A50 VA: 0x2017A50
	public static void WriteEscapedJavaScriptString(TextWriter writer, string s, char delimiter, bool appendDelimiters, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, IArrayPool<char> bufferPool, ref char[] writeBuffer) { }

	// RVA: 0x2018130 Offset: 0x2018130 VA: 0x2018130
	public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters, StringEscapeHandling stringEscapeHandling) { }

	// RVA: 0x2017FA4 Offset: 0x2017FA4 VA: 0x2017FA4
	private static int FirstCharToEscape(string s, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling) { }

	// RVA: 0x20183AC Offset: 0x20183AC VA: 0x20183AC
	public static bool TryGetDateFromConstructorJson(JsonReader reader, out DateTime dateTime, out string errorMessage) { }

	// RVA: 0x20186E0 Offset: 0x20186E0 VA: 0x20186E0
	private static bool TryGetDateConstructorValue(JsonReader reader, out Nullable<long> integer, out string errorMessage) { }
}

// Namespace: Newtonsoft.Json.Utilities
