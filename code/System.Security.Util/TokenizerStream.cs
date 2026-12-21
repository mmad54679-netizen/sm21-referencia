// namespace: System.Security.Util
// kind: class
// source: dump.cs lines 82263-82312

internal sealed class TokenizerStream // TypeDefIndex: 943
{
	// Fields
	private int m_countTokens; // 0x10
	private TokenizerShortBlock m_headTokens; // 0x18
	private TokenizerShortBlock m_lastTokens; // 0x20
	private TokenizerShortBlock m_currentTokens; // 0x28
	private int m_indexTokens; // 0x30
	private TokenizerStringBlock m_headStrings; // 0x38
	private TokenizerStringBlock m_currentStrings; // 0x40
	private int m_indexStrings; // 0x48

	// Methods

	// RVA: 0x207C204 Offset: 0x207C204 VA: 0x207C204
	internal void .ctor() { }

	// RVA: 0x207C668 Offset: 0x207C668 VA: 0x207C668
	internal void AddToken(short token) { }

	// RVA: 0x207CB94 Offset: 0x207CB94 VA: 0x207CB94
	internal void AddString(string str) { }

	// RVA: 0x207C29C Offset: 0x207C29C VA: 0x207C29C
	internal void Reset() { }

	// RVA: 0x207C2B8 Offset: 0x207C2B8 VA: 0x207C2B8
	internal short GetNextFullToken() { }

	// RVA: 0x207AD1C Offset: 0x207AD1C VA: 0x207AD1C
	internal short GetNextToken() { }

	// RVA: 0x207ADB8 Offset: 0x207ADB8 VA: 0x207ADB8
	internal string GetNextString() { }

	// RVA: 0x207AD34 Offset: 0x207AD34 VA: 0x207AD34
	internal void ThrowAwayNextString() { }

	// RVA: 0x207AD38 Offset: 0x207AD38 VA: 0x207AD38
	internal void TagLastToken(short tag) { }

	// RVA: 0x207CFA4 Offset: 0x207CFA4 VA: 0x207CFA4
	internal int GetTokenCount() { }

	// RVA: 0x207B99C Offset: 0x207B99C VA: 0x207B99C
	internal void GoToPosition(int position) { }
}

// Namespace: System.Security.Principal
[ComVisibleAttribute] // RVA: 0xD91048 Offset: 0xD91048 VA: 0xD91048
