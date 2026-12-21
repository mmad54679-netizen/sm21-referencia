// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85311-85375

public class SHA256Managed : SHA256 // TypeDefIndex: 1022
{
	// Fields
	private byte[] _buffer; // 0x28
	private long _count; // 0x30
	private uint[] _stateSHA256; // 0x38
	private uint[] _W; // 0x40
	private static readonly uint[] _K; // 0x0

	// Methods

	// RVA: 0x249A260 Offset: 0x249A260 VA: 0x249A260
	public void .ctor() { }

	// RVA: 0x249A4FC Offset: 0x249A4FC VA: 0x249A4FC Slot: 18
	public override void Initialize() { }

	// RVA: 0x249A54C Offset: 0x249A54C VA: 0x249A54C Slot: 19
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x249A768 Offset: 0x249A768 VA: 0x249A768 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x249A3DC Offset: 0x249A3DC VA: 0x249A3DC
	private void InitializeState() { }

	// RVA: 0x249A550 Offset: 0x249A550 VA: 0x249A550
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x249A76C Offset: 0x249A76C VA: 0x249A76C
	private byte[] _EndHash() { }

	// RVA: 0x249A94C Offset: 0x249A94C VA: 0x249A94C
	private static void SHATransform(uint* expandedBuffer, uint* state, byte* block) { }

	// RVA: 0x249B100 Offset: 0x249B100 VA: 0x249B100
	private static uint RotateRight(uint x, int n) { }

	// RVA: 0x249B070 Offset: 0x249B070 VA: 0x249B070
	private static uint Ch(uint x, uint y, uint z) { }

	// RVA: 0x249B0EC Offset: 0x249B0EC VA: 0x249B0EC
	private static uint Maj(uint x, uint y, uint z) { }

	// RVA: 0x249B108 Offset: 0x249B108 VA: 0x249B108
	private static uint sigma_0(uint x) { }

	// RVA: 0x249B174 Offset: 0x249B174 VA: 0x249B174
	private static uint sigma_1(uint x) { }

	// RVA: 0x249B080 Offset: 0x249B080 VA: 0x249B080
	private static uint Sigma_0(uint x) { }

	// RVA: 0x249B004 Offset: 0x249B004 VA: 0x249B004
	private static uint Sigma_1(uint x) { }

	// RVA: 0x249AF4C Offset: 0x249AF4C VA: 0x249AF4C
	private static void SHA256Expand(uint* x) { }

	// RVA: 0x249B1E0 Offset: 0x249B1E0 VA: 0x249B1E0
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91600 Offset: 0xD91600 VA: 0xD91600
