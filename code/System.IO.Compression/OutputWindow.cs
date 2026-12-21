// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307255-307290

internal sealed class OutputWindow // TypeDefIndex: 4956
{
	// Fields
	private readonly byte[] _window; // 0x10
	private int _end; // 0x18
	private int _bytesUsed; // 0x1C

	// Properties
	public int FreeBytes { get; }
	public int AvailableBytes { get; }

	// Methods

	// RVA: 0x26C5174 Offset: 0x26C5174 VA: 0x26C5174
	public void Write(byte b) { }

	// RVA: 0x26C51D8 Offset: 0x26C51D8 VA: 0x26C51D8
	public void WriteLengthDistance(int length, int distance) { }

	// RVA: 0x26C5044 Offset: 0x26C5044 VA: 0x26C5044
	public int CopyFrom(InputBuffer input, int length) { }

	// RVA: 0x26C5164 Offset: 0x26C5164 VA: 0x26C5164
	public int get_FreeBytes() { }

	// RVA: 0x26C5698 Offset: 0x26C5698 VA: 0x26C5698
	public int get_AvailableBytes() { }

	// RVA: 0x26C3CE0 Offset: 0x26C3CE0 VA: 0x26C3CE0
	public int CopyTo(byte[] output, int offset, int length) { }

	// RVA: 0x26C3C40 Offset: 0x26C3C40 VA: 0x26C3C40
	public void .ctor() { }
}

// Namespace: System.IO.Compression
