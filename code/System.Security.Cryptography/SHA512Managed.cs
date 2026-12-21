// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85473-85537

public class SHA512Managed : SHA512 // TypeDefIndex: 1026
{
	// Fields
	private byte[] _buffer; // 0x28
	private ulong _count; // 0x30
	private ulong[] _stateSHA512; // 0x38
	private ulong[] _W; // 0x40
	private static readonly ulong[] _K; // 0x0

	// Methods

	// RVA: 0x249C52C Offset: 0x249C52C VA: 0x249C52C
	public void .ctor() { }

	// RVA: 0x249C808 Offset: 0x249C808 VA: 0x249C808 Slot: 18
	public override void Initialize() { }

	// RVA: 0x249C858 Offset: 0x249C858 VA: 0x249C858 Slot: 19
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x249CA74 Offset: 0x249CA74 VA: 0x249CA74 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x249C6A8 Offset: 0x249C6A8 VA: 0x249C6A8
	private void InitializeState() { }

	// RVA: 0x249C85C Offset: 0x249C85C VA: 0x249C85C
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x249CA78 Offset: 0x249CA78 VA: 0x249CA78
	private byte[] _EndHash() { }

	// RVA: 0x249CC58 Offset: 0x249CC58 VA: 0x249CC58
	private static void SHATransform(ulong* expandedBuffer, ulong* state, byte* block) { }

	// RVA: 0x249D404 Offset: 0x249D404 VA: 0x249D404
	private static ulong RotateRight(ulong x, int n) { }

	// RVA: 0x249D374 Offset: 0x249D374 VA: 0x249D374
	private static ulong Ch(ulong x, ulong y, ulong z) { }

	// RVA: 0x249D3F0 Offset: 0x249D3F0 VA: 0x249D3F0
	private static ulong Maj(ulong x, ulong y, ulong z) { }

	// RVA: 0x249D384 Offset: 0x249D384 VA: 0x249D384
	private static ulong Sigma_0(ulong x) { }

	// RVA: 0x249D308 Offset: 0x249D308 VA: 0x249D308
	private static ulong Sigma_1(ulong x) { }

	// RVA: 0x249D40C Offset: 0x249D40C VA: 0x249D40C
	private static ulong sigma_0(ulong x) { }

	// RVA: 0x249D478 Offset: 0x249D478 VA: 0x249D478
	private static ulong sigma_1(ulong x) { }

	// RVA: 0x249D250 Offset: 0x249D250 VA: 0x249D250
	private static void SHA512Expand(ulong* x) { }

	// RVA: 0x249D4E4 Offset: 0x249D4E4 VA: 0x249D4E4
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91650 Offset: 0xD91650 VA: 0xD91650
