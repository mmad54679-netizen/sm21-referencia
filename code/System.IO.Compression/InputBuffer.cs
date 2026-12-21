// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307071-307123

internal sealed class InputBuffer // TypeDefIndex: 4951
{
	// Fields
	private byte[] _buffer; // 0x10
	private int _start; // 0x18
	private int _end; // 0x1C
	private uint _bitBuffer; // 0x20
	private int _bitsInBuffer; // 0x24

	// Properties
	public int AvailableBits { get; }
	public int AvailableBytes { get; }

	// Methods

	// RVA: 0x26C5460 Offset: 0x26C5460 VA: 0x26C5460
	public int get_AvailableBits() { }

	// RVA: 0x26C5468 Offset: 0x26C5468 VA: 0x26C5468
	public int get_AvailableBytes() { }

	// RVA: 0x26C41B4 Offset: 0x26C41B4 VA: 0x26C41B4
	public bool EnsureBitsAvailable(int count) { }

	// RVA: 0x26C3A8C Offset: 0x26C3A8C VA: 0x26C3A8C
	public uint TryLoad16Bits() { }

	// RVA: 0x26C5498 Offset: 0x26C5498 VA: 0x26C5498
	private uint GetBitMask(int count) { }

	// RVA: 0x26C4270 Offset: 0x26C4270 VA: 0x26C4270
	public int GetBits(int count) { }

	// RVA: 0x26C54A8 Offset: 0x26C54A8 VA: 0x26C54A8
	public int CopyTo(byte[] output, int offset, int length) { }

	// RVA: 0x26C5488 Offset: 0x26C5488 VA: 0x26C5488
	public bool NeedsInput() { }

	// RVA: 0x26C3CD0 Offset: 0x26C3CD0 VA: 0x26C3CD0
	public void SetInput(byte[] buffer, int offset, int length) { }

	// RVA: 0x26C3B88 Offset: 0x26C3B88 VA: 0x26C3B88
	public void SkipBits(int n) { }

	// RVA: 0x26C5020 Offset: 0x26C5020 VA: 0x26C5020
	public void SkipToByteBoundary() { }

	// RVA: 0x26C3CA0 Offset: 0x26C3CA0 VA: 0x26C3CA0
	public void .ctor() { }
}

// Namespace: System.IO.Compression
