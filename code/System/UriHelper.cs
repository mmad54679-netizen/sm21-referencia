// namespace: System
// kind: class
// source: dump.cs lines 211022-211066

internal static class UriHelper // TypeDefIndex: 2570
{
	// Fields
	private static readonly char[] HexUpperChars; // 0x0

	// Methods

	// RVA: 0x2626308 Offset: 0x2626308 VA: 0x2626308
	internal static char[] EscapeString(string input, int start, int end, char[] dest, ref int destPos, bool isUriString, char force1, char force2, char rsvd) { }

	// RVA: 0x262F1D8 Offset: 0x262F1D8 VA: 0x262F1D8
	private static char[] EnsureDestinationSize(char* pStr, char[] dest, int currentInputPos, short charsToAdd, short minReallocateChars, ref int destPos, int prevInputPos) { }

	// RVA: 0x2624574 Offset: 0x2624574 VA: 0x2624574
	internal static char[] UnescapeString(string input, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery) { }

	// RVA: 0x262C0E0 Offset: 0x262C0E0 VA: 0x262C0E0
	internal static char[] UnescapeString(char* pStr, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery) { }

	// RVA: 0x262F6A0 Offset: 0x262F6A0 VA: 0x262F6A0
	internal static void MatchUTF8Sequence(char* pDest, char[] dest, ref int destOffset, char[] unescapedChars, int charCount, byte[] bytes, int byteCount, bool isQuery, bool iriParsing) { }

	// RVA: 0x262F304 Offset: 0x262F304 VA: 0x262F304
	internal static void EscapeAsciiChar(char ch, char[] to, ref int pos) { }

	// RVA: 0x262BDE8 Offset: 0x262BDE8 VA: 0x262BDE8
	internal static char EscapedAscii(char digit, char next) { }

	// RVA: 0x262F614 Offset: 0x262F614 VA: 0x262F614
	internal static bool IsNotSafeForUnescape(char ch) { }

	// RVA: 0x262F518 Offset: 0x262F518 VA: 0x262F518
	private static bool IsReservedUnreservedOrHash(char c) { }

	// RVA: 0x262F448 Offset: 0x262F448 VA: 0x262F448
	internal static bool IsUnreserved(char c) { }

	// RVA: 0x262D428 Offset: 0x262D428 VA: 0x262D428
	internal static bool Is3986Unreserved(char c) { }

	// RVA: 0x262FBA8 Offset: 0x262FBA8 VA: 0x262FBA8
	private static void .cctor() { }
}

// Namespace: System
