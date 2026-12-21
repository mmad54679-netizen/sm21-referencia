// namespace: System
// kind: struct
// source: dump.cs lines 48565-48660

internal struct __DTString // TypeDefIndex: 231
{
	// Fields
	internal string Value; // 0x0
	internal int Index; // 0x8
	internal int len; // 0xC
	internal char m_current; // 0x10
	private CompareInfo m_info; // 0x18
	private bool m_checkDigitToken; // 0x20
	private static char[] WhiteSpaceChecks; // 0x0

	// Properties
	internal CompareInfo CompareInfo { get; }

	// Methods

	// RVA: 0xF5FCEC Offset: 0xF5FCEC VA: 0xF5FCEC
	internal void .ctor(string str, DateTimeFormatInfo dtfi, bool checkDigitToken) { }

	// RVA: 0xF5FD1C Offset: 0xF5FD1C VA: 0xF5FD1C
	internal void .ctor(string str, DateTimeFormatInfo dtfi) { }

	// RVA: 0xF5FD24 Offset: 0xF5FD24 VA: 0xF5FD24
	internal CompareInfo get_CompareInfo() { }

	// RVA: 0xF5FD2C Offset: 0xF5FD2C VA: 0xF5FD2C
	internal bool GetNext() { }

	// RVA: 0xF5FD34 Offset: 0xF5FD34 VA: 0xF5FD34
	internal bool AtEnd() { }

	// RVA: 0xF5FD44 Offset: 0xF5FD44 VA: 0xF5FD44
	internal bool Advance(int count) { }

	// RVA: 0xF5FD4C Offset: 0xF5FD4C VA: 0xF5FD4C
	internal void GetRegularToken(out TokenType tokenType, out int tokenValue, DateTimeFormatInfo dtfi) { }

	// RVA: 0xF5FD54 Offset: 0xF5FD54 VA: 0xF5FD54
	internal TokenType GetSeparatorToken(DateTimeFormatInfo dtfi, out int indexBeforeSeparator, out char charBeforeSeparator) { }

	// RVA: 0xF5FD5C Offset: 0xF5FD5C VA: 0xF5FD5C
	internal bool MatchSpecifiedWord(string target) { }

	// RVA: 0xF5FD64 Offset: 0xF5FD64 VA: 0xF5FD64
	internal bool MatchSpecifiedWord(string target, int endIndex) { }

	// RVA: 0xF5FD6C Offset: 0xF5FD6C VA: 0xF5FD6C
	internal bool MatchSpecifiedWords(string target, bool checkWordBoundary, ref int matchLength) { }

	// RVA: 0xF5FD78 Offset: 0xF5FD78 VA: 0xF5FD78
	internal bool Match(string str) { }

	// RVA: 0xF5FD80 Offset: 0xF5FD80 VA: 0xF5FD80
	internal bool Match(char ch) { }

	// RVA: 0xF5FD88 Offset: 0xF5FD88 VA: 0xF5FD88
	internal int MatchLongestWords(string[] words, ref int maxMatchStrLen) { }

	// RVA: 0xF5FD90 Offset: 0xF5FD90 VA: 0xF5FD90
	internal int GetRepeatCount() { }

	// RVA: 0xF5FD98 Offset: 0xF5FD98 VA: 0xF5FD98
	internal bool GetNextDigit() { }

	// RVA: 0xF5FDA0 Offset: 0xF5FDA0 VA: 0xF5FDA0
	internal char GetChar() { }

	// RVA: 0xF5FDA8 Offset: 0xF5FDA8 VA: 0xF5FDA8
	internal int GetDigit() { }

	// RVA: 0xF5FDB0 Offset: 0xF5FDB0 VA: 0xF5FDB0
	internal void SkipWhiteSpaces() { }

	// RVA: 0xF5FDB8 Offset: 0xF5FDB8 VA: 0xF5FDB8
	internal bool SkipWhiteSpaceCurrent() { }

	// RVA: 0xF5FDC0 Offset: 0xF5FDC0 VA: 0xF5FDC0
	internal void TrimTail() { }

	// RVA: 0xF5FDC8 Offset: 0xF5FDC8 VA: 0xF5FDC8
	internal void RemoveTrailingInQuoteSpaces() { }

	// RVA: 0xF5FDD0 Offset: 0xF5FDD0 VA: 0xF5FDD0
	internal void RemoveLeadingInQuoteSpaces() { }

	// RVA: 0xF5FDD8 Offset: 0xF5FDD8 VA: 0xF5FDD8
	internal DTSubString GetSubString() { }

	// RVA: 0xF5FDE0 Offset: 0xF5FDE0 VA: 0xF5FDE0
	internal void ConsumeSubString(DTSubString sub) { }

	// RVA: 0x2859E5C Offset: 0x2859E5C VA: 0x2859E5C
	private static void .cctor() { }
}

// Namespace: System
