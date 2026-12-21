// namespace: System.Xml
// kind: class
// source: dump.cs lines 176243-176265

internal abstract class Base64Encoder // TypeDefIndex: 1785
{
	// Fields
	private byte[] leftOverBytes; // 0x10
	private int leftOverBytesCount; // 0x18
	private char[] charsLine; // 0x20

	// Methods

	// RVA: 0x1EF2248 Offset: 0x1EF2248 VA: 0x1EF2248
	internal void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract void WriteChars(char[] chars, int index, int count);

	// RVA: 0x1EF22AC Offset: 0x1EF22AC VA: 0x1EF22AC
	internal void Encode(byte[] buffer, int index, int count) { }

	// RVA: 0x1EF25E0 Offset: 0x1EF25E0 VA: 0x1EF25E0
	internal void Flush() { }
}

// Namespace: System.Xml
