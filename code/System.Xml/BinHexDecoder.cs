// namespace: System.Xml
// kind: class
// source: dump.cs lines 176296-176323

internal class BinHexDecoder : IncrementalReadDecoder // TypeDefIndex: 1788
{
	// Fields
	private byte[] buffer; // 0x10
	private int curIndex; // 0x18
	private int endIndex; // 0x1C
	private bool hasHalfByteCached; // 0x20
	private byte cachedHalfByte; // 0x21

	// Properties
	internal override bool IsFull { get; }

	// Methods

	// RVA: 0x1EF2698 Offset: 0x1EF2698 VA: 0x1EF2698 Slot: 4
	internal override bool get_IsFull() { }

	// RVA: 0x1EF26A8 Offset: 0x1EF26A8 VA: 0x1EF26A8 Slot: 5
	internal override int Decode(char[] chars, int startPos, int len) { }

	// RVA: 0x1EF2A28 Offset: 0x1EF2A28 VA: 0x1EF2A28
	public static byte[] Decode(char[] chars, bool allowOddChars) { }

	// RVA: 0x1EF2830 Offset: 0x1EF2830 VA: 0x1EF2830
	private static void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, ref bool hasHalfByteCached, ref byte cachedHalfByte, out int charsDecoded, out int bytesDecoded) { }
}

// Namespace: System.Xml
