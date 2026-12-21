// namespace: System.Text
// kind: class
// source: dump.cs lines 61275-61305

internal static class EncodingHelper // TypeDefIndex: 479
{
	// Fields
	private static Encoding utf8EncodingWithoutMarkers; // 0x0
	private static readonly object lockobj; // 0x8
	private static Assembly i18nAssembly; // 0x10
	private static bool i18nDisabled; // 0x18

	// Properties
	internal static Encoding UTF8Unmarked { get; }

	// Methods

	// RVA: 0x237F658 Offset: 0x237F658 VA: 0x237F658
	internal static Encoding get_UTF8Unmarked() { }

	// RVA: 0x237F830 Offset: 0x237F830 VA: 0x237F830
	internal static string InternalCodePage(ref int code_page) { }

	// RVA: 0x237DEE8 Offset: 0x237DEE8 VA: 0x237DEE8
	internal static Encoding GetDefaultEncoding() { }

	// RVA: 0x237C520 Offset: 0x237C520 VA: 0x237C520
	internal static object InvokeI18N(string name, object[] args) { }

	// RVA: 0x237F834 Offset: 0x237F834 VA: 0x237F834
	private static void .cctor() { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8EAD0 Offset: 0xD8EAD0 VA: 0xD8EAD0
