// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421722-421777

internal class OutputBuffer // TypeDefIndex: 7803
{
	// Fields
	private byte[] byteBuffer; // 0x10
	private int pos; // 0x18
	private uint bitBuf; // 0x1C
	private int bitCount; // 0x20

	// Properties
	internal int BytesWritten { get; }
	internal int FreeBytes { get; }
	internal int BitsInBuffer { get; }

	// Methods

	// RVA: 0x2AEDC50 Offset: 0x2AEDC50 VA: 0x2AEDC50
	internal void UpdateBuffer(byte[] output) { }

	// RVA: 0x2AF2854 Offset: 0x2AF2854 VA: 0x2AF2854
	internal int get_BytesWritten() { }

	// RVA: 0x2AEA7A0 Offset: 0x2AEA7A0 VA: 0x2AEA7A0
	internal int get_FreeBytes() { }

	// RVA: 0x2AEA9E0 Offset: 0x2AEA9E0 VA: 0x2AEA9E0
	internal void WriteUInt16(ushort value) { }

	// RVA: 0x2AEA7E0 Offset: 0x2AEA7E0 VA: 0x2AEA7E0
	internal void WriteBits(int n, uint bits) { }

	// RVA: 0x2AEA884 Offset: 0x2AEA884 VA: 0x2AEA884
	internal void FlushBits() { }

	// RVA: 0x2AEA964 Offset: 0x2AEA964 VA: 0x2AEA964
	internal void WriteBytes(byte[] byteArray, int offset, int count) { }

	// RVA: 0x2AF285C Offset: 0x2AF285C VA: 0x2AF285C
	private void WriteBytesUnaligned(byte[] byteArray, int offset, int count) { }

	// RVA: 0x2AF28F8 Offset: 0x2AF28F8 VA: 0x2AF28F8
	private void WriteByteUnaligned(byte b) { }

	// RVA: 0x2AEA7C4 Offset: 0x2AEA7C4 VA: 0x2AEA7C4
	internal int get_BitsInBuffer() { }

	// RVA: 0x2AEDC5C Offset: 0x2AEDC5C VA: 0x2AEDC5C
	internal OutputBuffer.BufferState DumpState() { }

	// RVA: 0x2AEDC88 Offset: 0x2AEDC88 VA: 0x2AEDC88
	internal void RestoreState(OutputBuffer.BufferState state) { }

	// RVA: 0x2AED864 Offset: 0x2AED864 VA: 0x2AED864
	public void .ctor() { }
}

// Namespace: 
