// namespace: (global)
// kind: class
// source: dump.cs lines 60975-61008

internal sealed class UTF7Encoding.DecoderUTF7FallbackBuffer : DecoderFallbackBuffer // TypeDefIndex: 473
{
	// Fields
	private char cFallback; // 0x20
	private int iCount; // 0x24
	private int iSize; // 0x28

	// Properties
	public override int Remaining { get; }

	// Methods

	// RVA: 0x213292C Offset: 0x213292C VA: 0x213292C
	public void .ctor(UTF7Encoding.DecoderUTF7Fallback fallback) { }

	// RVA: 0x21329B0 Offset: 0x21329B0 VA: 0x21329B0 Slot: 4
	public override bool Fallback(byte[] bytesUnknown, int index) { }

	// RVA: 0x21329FC Offset: 0x21329FC VA: 0x21329FC Slot: 5
	public override char GetNextChar() { }

	// RVA: 0x2132A1C Offset: 0x2132A1C VA: 0x2132A1C Slot: 6
	public override int get_Remaining() { }

	// RVA: 0x2132A28 Offset: 0x2132A28 VA: 0x2132A28 Slot: 7
	public override void Reset() { }

	// RVA: 0x2132A38 Offset: 0x2132A38 VA: 0x2132A38 Slot: 9
	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8EABC Offset: 0xD8EABC VA: 0xD8EABC
[Serializable]
