// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209248-209276

internal class BufferOffsetSize // TypeDefIndex: 2522
{
	// Fields
	public byte[] Buffer; // 0x10
	public int Offset; // 0x18
	public int Size; // 0x1C
	public int TotalBytes; // 0x20
	public bool Complete; // 0x24

	// Properties
	public int EndOffset { get; }
	public int Remaining { get; }

	// Methods

	// RVA: 0x1CF6E00 Offset: 0x1CF6E00 VA: 0x1CF6E00
	public int get_EndOffset() { }

	// RVA: 0x1CF6E0C Offset: 0x1CF6E0C VA: 0x1CF6E0C
	public int get_Remaining() { }

	// RVA: 0x1CF698C Offset: 0x1CF698C VA: 0x1CF698C
	public void .ctor(byte[] buffer, int offset, int size) { }

	// RVA: 0x1CF6E34 Offset: 0x1CF6E34 VA: 0x1CF6E34 Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Net.Security
