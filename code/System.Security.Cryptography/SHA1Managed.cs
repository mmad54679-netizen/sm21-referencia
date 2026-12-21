// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85255-85294

public class SHA1Managed : SHA1 // TypeDefIndex: 1020
{
	// Fields
	private byte[] _buffer; // 0x28
	private long _count; // 0x30
	private uint[] _stateSHA1; // 0x38
	private uint[] _expandedBuffer; // 0x40

	// Methods

	// RVA: 0x24996B0 Offset: 0x24996B0 VA: 0x24996B0
	public void .ctor() { }

	// RVA: 0x2499864 Offset: 0x2499864 VA: 0x2499864 Slot: 18
	public override void Initialize() { }

	// RVA: 0x24998B4 Offset: 0x24998B4 VA: 0x24998B4 Slot: 19
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x2499A68 Offset: 0x2499A68 VA: 0x2499A68 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x24997A4 Offset: 0x24997A4 VA: 0x24997A4
	private void InitializeState() { }

	// RVA: 0x24998B8 Offset: 0x24998B8 VA: 0x24998B8
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x2499A6C Offset: 0x2499A6C VA: 0x2499A6C
	private byte[] _EndHash() { }

	// RVA: 0x2499C4C Offset: 0x2499C4C VA: 0x2499C4C
	private static void SHATransform(uint* expandedBuffer, uint* state, byte* block) { }

	// RVA: 0x249A1F8 Offset: 0x249A1F8 VA: 0x249A1F8
	private static void SHAExpand(uint* x) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD915D8 Offset: 0xD915D8 VA: 0xD915D8
