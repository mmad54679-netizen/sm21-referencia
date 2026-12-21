// namespace: System.Security.Util
// kind: class
// source: dump.cs lines 82120-82161

internal sealed class Tokenizer // TypeDefIndex: 936
{
	// Fields
	public int LineNo; // 0x10
	private int _inProcessingTag; // 0x14
	private byte[] _inBytes; // 0x18
	private char[] _inChars; // 0x20
	private string _inString; // 0x28
	private int _inIndex; // 0x30
	private int _inSize; // 0x34
	private int _inSavedCharacter; // 0x38
	private Tokenizer.TokenSource _inTokenSource; // 0x3C
	private Tokenizer.ITokenReader _inTokenReader; // 0x40
	private Tokenizer.StringMaker _maker; // 0x48
	private string[] _searchStrings; // 0x50
	private string[] _replaceStrings; // 0x58
	private int _inNestedIndex; // 0x60
	private int _inNestedSize; // 0x64
	private string _inNestedString; // 0x68

	// Methods

	// RVA: 0x207C4CC Offset: 0x207C4CC VA: 0x207C4CC
	internal void BasicInitialization() { }

	// RVA: 0x207C3A8 Offset: 0x207C3A8 VA: 0x207C3A8
	public void Recycle() { }

	// RVA: 0x207C480 Offset: 0x207C480 VA: 0x207C480
	internal void .ctor(string input) { }

	// RVA: 0x207BA00 Offset: 0x207BA00 VA: 0x207BA00
	internal void ChangeFormat(Encoding encoding) { }

	// RVA: 0x207B180 Offset: 0x207B180 VA: 0x207B180
	internal void GetTokens(TokenizerStream stream, int maxNum, bool endAfterKet) { }

	// RVA: 0x207CB7C Offset: 0x207CB7C VA: 0x207CB7C
	private string GetStringToken() { }
}

// Namespace: 
