// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 381859-381930

internal static class StringUtils // TypeDefIndex: 6861
{
	// Methods

	[NullableContextAttribute] // RVA: 0xE1B2D4 Offset: 0xE1B2D4 VA: 0xE1B2D4
	// RVA: 0x201131C Offset: 0x201131C VA: 0x201131C
	public static bool IsNullOrEmpty(string value) { }

	[ExtensionAttribute] // RVA: 0xE1B2E8 Offset: 0xE1B2E8 VA: 0xE1B2E8
	// RVA: 0x20061F0 Offset: 0x20061F0 VA: 0x20061F0
	public static string FormatWith(string format, IFormatProvider provider, object arg0) { }

	[ExtensionAttribute] // RVA: 0xE1B2F8 Offset: 0xE1B2F8 VA: 0xE1B2F8
	// RVA: 0x2006A1C Offset: 0x2006A1C VA: 0x2006A1C
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1) { }

	[ExtensionAttribute] // RVA: 0xE1B308 Offset: 0xE1B308 VA: 0xE1B308
	// RVA: 0x201EBA0 Offset: 0x201EBA0 VA: 0x201EBA0
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2) { }

	[NullableContextAttribute] // RVA: 0xE1B318 Offset: 0xE1B318 VA: 0xE1B318
	[ExtensionAttribute] // RVA: 0xE1B318 Offset: 0xE1B318 VA: 0xE1B318
	// RVA: 0x201ECB8 Offset: 0x201ECB8 VA: 0x201ECB8
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2, object arg3) { }

	[ExtensionAttribute] // RVA: 0xE1B354 Offset: 0xE1B354 VA: 0xE1B354
	// RVA: 0x201EB28 Offset: 0x201EB28 VA: 0x201EB28
	private static string FormatWith(string format, IFormatProvider provider, object[] args) { }

	// RVA: 0x20182EC Offset: 0x20182EC VA: 0x20182EC
	public static StringWriter CreateStringWriter(int capacity) { }

	// RVA: 0x201806C Offset: 0x201806C VA: 0x201806C
	public static void ToCharAsUnicode(char c, char[] buffer) { }

	[ExtensionAttribute] // RVA: 0xE1B364 Offset: 0xE1B364 VA: 0xE1B364
	// RVA: -1 Offset: -1
	public static TSource ForgivingCaseSensitiveFind<TSource>(IEnumerable<TSource> source, Func<TSource, string> valueSelector, string testValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F41D6C Offset: 0x1F41D6C VA: 0x1F41D6C
	|-StringUtils.ForgivingCaseSensitiveFind<JsonProperty>
	|-StringUtils.ForgivingCaseSensitiveFind<object>
	*/

	// RVA: 0x201EE04 Offset: 0x201EE04 VA: 0x201EE04
	public static string ToCamelCase(string s) { }

	// RVA: 0x201F028 Offset: 0x201F028 VA: 0x201F028
	private static char ToLower(char c) { }

	// RVA: 0x201F0C4 Offset: 0x201F0C4 VA: 0x201F0C4
	public static bool IsHighSurrogate(char c) { }

	// RVA: 0x201F12C Offset: 0x201F12C VA: 0x201F12C
	public static bool IsLowSurrogate(char c) { }

	[ExtensionAttribute] // RVA: 0xE1B374 Offset: 0xE1B374 VA: 0xE1B374
	// RVA: 0x201F194 Offset: 0x201F194 VA: 0x201F194
	public static bool StartsWith(string source, char value) { }

	[ExtensionAttribute] // RVA: 0xE1B384 Offset: 0xE1B384 VA: 0xE1B384
	// RVA: 0x201F1E4 Offset: 0x201F1E4 VA: 0x201F1E4
	public static bool EndsWith(string source, char value) { }

	[ExtensionAttribute] // RVA: 0xE1B394 Offset: 0xE1B394 VA: 0xE1B394
	// RVA: 0x201D508 Offset: 0x201D508 VA: 0x201D508
	public static string Trim(string s, int start, int length) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE13D64 Offset: 0xE13D64 VA: 0xE13D64
