// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421605-421658

internal class InputBuffer // TypeDefIndex: 7800
{
	// Fields
	private byte[] buffer; // 0x10
	private int start; // 0x18
	private int end; // 0x1C
	private uint bitBuffer; // 0x20
	private int bitsInBuffer; // 0x24

	// Properties
	public int AvailableBits { get; }
	public int AvailableBytes { get; }

	// Methods

	// RVA: 0x2AF26D8 Offset: 0x2AF26D8 VA: 0x2AF26D8
	public int get_AvailableBits() { }

	// RVA: 0x2AF26E0 Offset: 0x2AF26E0 VA: 0x2AF26E0
	public int get_AvailableBytes() { }

	// RVA: 0x2AF1498 Offset: 0x2AF1498 VA: 0x2AF1498
	public bool EnsureBitsAvailable(int count) { }

	// RVA: 0x2AF0DD4 Offset: 0x2AF0DD4 VA: 0x2AF0DD4
	public uint TryLoad16Bits() { }

	// RVA: 0x2AF2700 Offset: 0x2AF2700 VA: 0x2AF2700
	private uint GetBitMask(int count) { }

	// RVA: 0x2AEF550 Offset: 0x2AEF550 VA: 0x2AEF550
	public int GetBits(int count) { }

	// RVA: 0x2AF2710 Offset: 0x2AF2710 VA: 0x2AF2710
	public int CopyTo(byte[] output, int offset, int length) { }

	// RVA: 0x2AF0FB4 Offset: 0x2AF0FB4 VA: 0x2AF0FB4
	public bool NeedsInput() { }

	// RVA: 0x2AF0F64 Offset: 0x2AF0F64 VA: 0x2AF0F64
	public void SetInput(byte[] buffer, int offset, int length) { }

	// RVA: 0x2AF0ED0 Offset: 0x2AF0ED0 VA: 0x2AF0ED0
	public void SkipBits(int n) { }

	// RVA: 0x2AEF6CC Offset: 0x2AEF6CC VA: 0x2AEF6CC
	public void SkipToByteBoundary() { }

	// RVA: 0x2AF0F44 Offset: 0x2AF0F44 VA: 0x2AF0F44
	public void .ctor() { }
}

// Namespace: Unity.IO.Compression
[Serializable]
