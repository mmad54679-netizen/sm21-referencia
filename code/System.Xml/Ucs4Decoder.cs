// namespace: System.Xml
// kind: class
// source: dump.cs lines 189297-189324

internal abstract class Ucs4Decoder : Decoder // TypeDefIndex: 2003
{
	// Fields
	internal byte[] lastBytes; // 0x20
	internal int lastBytesCount; // 0x28

	// Methods

	// RVA: 0x1AAED4C Offset: 0x1AAED4C VA: 0x1AAED4C Slot: 5
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: -1 Offset: -1 Slot: 13
	internal abstract int GetFullChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	// RVA: 0x1AAED68 Offset: 0x1AAED68 VA: 0x1AAED68 Slot: 8
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x1AAEEF4 Offset: 0x1AAEEF4 VA: 0x1AAEEF4 Slot: 11
	public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	// RVA: 0x1AAF118 Offset: 0x1AAF118 VA: 0x1AAF118
	internal void Ucs4ToUTF16(uint code, char[] chars, int charIndex) { }

	// RVA: 0x1AAF180 Offset: 0x1AAF180 VA: 0x1AAF180
	protected void .ctor() { }
}

// Namespace: System.Xml
