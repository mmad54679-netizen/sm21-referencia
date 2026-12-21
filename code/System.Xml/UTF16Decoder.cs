// namespace: System.Xml
// kind: class
// source: dump.cs lines 189117-189141

internal class UTF16Decoder : Decoder // TypeDefIndex: 1996
{
	// Fields
	private bool bigEndian; // 0x20
	private int lastByte; // 0x24

	// Methods

	// RVA: 0x1AAE644 Offset: 0x1AAE644 VA: 0x1AAE644
	public void .ctor(bool bigEndian) { }

	// RVA: 0x1AAE67C Offset: 0x1AAE67C VA: 0x1AAE67C Slot: 5
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	// RVA: 0x1AAE68C Offset: 0x1AAE68C VA: 0x1AAE68C Slot: 6
	public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	// RVA: 0x1AAE7BC Offset: 0x1AAE7BC VA: 0x1AAE7BC Slot: 8
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	// RVA: 0x1AAEA24 Offset: 0x1AAEA24 VA: 0x1AAEA24 Slot: 11
	public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }
}

// Namespace: System.Xml
