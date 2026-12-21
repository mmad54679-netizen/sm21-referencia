// namespace: System.Xml
// kind: class
// source: dump.cs lines 188431-188475

internal static class ValidateNames // TypeDefIndex: 1984
{
	// Fields
	private static XmlCharType xmlCharType; // 0x0

	// Methods

	// RVA: 0x1AB024C Offset: 0x1AB024C VA: 0x1AB024C
	internal static int ParseNmtoken(string s, int offset) { }

	// RVA: 0x1AB0338 Offset: 0x1AB0338 VA: 0x1AB0338
	internal static int ParseNmtokenNoNamespaces(string s, int offset) { }

	// RVA: 0x1AB0440 Offset: 0x1AB0440 VA: 0x1AB0440
	internal static int ParseNameNoNamespaces(string s, int offset) { }

	// RVA: 0x1AB05C8 Offset: 0x1AB05C8 VA: 0x1AB05C8
	internal static bool IsNameNoNamespaces(string s) { }

	// RVA: 0x1AB0658 Offset: 0x1AB0658 VA: 0x1AB0658
	internal static int ParseNCName(string s, int offset) { }

	// RVA: 0x1AB07A4 Offset: 0x1AB07A4 VA: 0x1AB07A4
	internal static int ParseNCName(string s) { }

	// RVA: 0x1AB080C Offset: 0x1AB080C VA: 0x1AB080C
	internal static int ParseQName(string s, int offset, out int colonOffset) { }

	// RVA: 0x1AB0908 Offset: 0x1AB0908 VA: 0x1AB0908
	internal static void ParseQNameThrow(string s, out string prefix, out string localName) { }

	// RVA: 0x1AB0A24 Offset: 0x1AB0A24 VA: 0x1AB0A24
	internal static void ThrowInvalidName(string s, int offsetStartChar, int offsetBadChar) { }

	// RVA: 0x1AB0CB8 Offset: 0x1AB0CB8 VA: 0x1AB0CB8
	internal static Exception GetInvalidNameException(string s, int offsetStartChar, int offsetBadChar) { }

	// RVA: 0x1AB0E64 Offset: 0x1AB0E64 VA: 0x1AB0E64
	internal static void SplitQName(string name, out string prefix, out string lname) { }

	// RVA: 0x1AB0FB4 Offset: 0x1AB0FB4 VA: 0x1AB0FB4
	private static void .cctor() { }
}

// Namespace: System.Xml
