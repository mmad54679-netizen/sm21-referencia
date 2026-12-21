// namespace: (global)
// kind: class
// source: dump.cs lines 82177-82205

internal sealed class Tokenizer.StringMaker // TypeDefIndex: 938
{
	// Fields
	private string[] aStrings; // 0x10
	private uint cStringsMax; // 0x18
	private uint cStringsUsed; // 0x1C
	public StringBuilder _outStringBuilder; // 0x20
	public char[] _outChars; // 0x28
	public int _outIndex; // 0x30

	// Methods

	// RVA: 0x207CCE0 Offset: 0x207CCE0 VA: 0x207CCE0
	private static uint HashString(string str) { }

	// RVA: 0x207CD4C Offset: 0x207CD4C VA: 0x207CD4C
	private static uint HashCharArray(char[] a, int l) { }

	// RVA: 0x207CDB4 Offset: 0x207CDB4 VA: 0x207CDB4
	public void .ctor() { }

	// RVA: 0x207CE3C Offset: 0x207CE3C VA: 0x207CE3C
	private bool CompareStringAndChars(string str, char[] a, int l) { }

	// RVA: 0x2077BE4 Offset: 0x2077BE4 VA: 0x2077BE4
	public string MakeString() { }
}

// Namespace: 
