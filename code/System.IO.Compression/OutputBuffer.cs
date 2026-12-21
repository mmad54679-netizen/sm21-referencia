// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307188-307240

internal sealed class OutputBuffer // TypeDefIndex: 4954
{
	// Fields
	private byte[] _byteBuffer; // 0x10
	private int _pos; // 0x18
	private uint _bitBuf; // 0x1C
	private int _bitCount; // 0x20

	// Properties
	internal int BytesWritten { get; }
	internal int FreeBytes { get; }
	internal int BitsInBuffer { get; }

	// Methods

	// RVA: 0x26C1EF4 Offset: 0x26C1EF4 VA: 0x26C1EF4
	internal void UpdateBuffer(byte[] output) { }

	// RVA: 0x26C55DC Offset: 0x26C55DC VA: 0x26C55DC
	internal int get_BytesWritten() { }

	// RVA: 0x26BF070 Offset: 0x26BF070 VA: 0x26BF070
	internal int get_FreeBytes() { }

	// RVA: 0x26BF2B0 Offset: 0x26BF2B0 VA: 0x26BF2B0
	internal void WriteUInt16(ushort value) { }

	// RVA: 0x26BF0B0 Offset: 0x26BF0B0 VA: 0x26BF0B0
	internal void WriteBits(int n, uint bits) { }

	// RVA: 0x26BF154 Offset: 0x26BF154 VA: 0x26BF154
	internal void FlushBits() { }

	// RVA: 0x26BF234 Offset: 0x26BF234 VA: 0x26BF234
	internal void WriteBytes(byte[] byteArray, int offset, int count) { }

	// RVA: 0x26C55E4 Offset: 0x26C55E4 VA: 0x26C55E4
	private void WriteBytesUnaligned(byte[] byteArray, int offset, int count) { }

	// RVA: 0x26C5680 Offset: 0x26C5680 VA: 0x26C5680
	private void WriteByteUnaligned(byte b) { }

	// RVA: 0x26BF094 Offset: 0x26BF094 VA: 0x26BF094
	internal int get_BitsInBuffer() { }

	// RVA: 0x26C1F00 Offset: 0x26C1F00 VA: 0x26C1F00
	internal OutputBuffer.BufferState DumpState() { }

	// RVA: 0x26C1F2C Offset: 0x26C1F2C VA: 0x26C1F2C
	internal void RestoreState(OutputBuffer.BufferState state) { }
}

// Namespace: 
