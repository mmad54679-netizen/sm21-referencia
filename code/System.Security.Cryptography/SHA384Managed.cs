// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85392-85456

public class SHA384Managed : SHA384 // TypeDefIndex: 1024
{
	// Fields
	private byte[] _buffer; // 0x28
	private ulong _count; // 0x30
	private ulong[] _stateSHA384; // 0x38
	private ulong[] _W; // 0x40
	private static readonly ulong[] _K; // 0x0

	// Methods

	// RVA: 0x249B288 Offset: 0x249B288 VA: 0x249B288
	public void .ctor() { }

	// RVA: 0x249B564 Offset: 0x249B564 VA: 0x249B564 Slot: 18
	public override void Initialize() { }

	// RVA: 0x249B5B4 Offset: 0x249B5B4 VA: 0x249B5B4 Slot: 19
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x249B7D0 Offset: 0x249B7D0 VA: 0x249B7D0 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x249B404 Offset: 0x249B404 VA: 0x249B404
	private void InitializeState() { }

	// RVA: 0x249B5B8 Offset: 0x249B5B8 VA: 0x249B5B8
	private void _HashData(byte[] partIn, int ibStart, int cbSize) { }

	// RVA: 0x249B7D4 Offset: 0x249B7D4 VA: 0x249B7D4
	private byte[] _EndHash() { }

	// RVA: 0x249B9B4 Offset: 0x249B9B4 VA: 0x249B9B4
	private static void SHATransform(ulong* expandedBuffer, ulong* state, byte* block) { }

	// RVA: 0x249C3A4 Offset: 0x249C3A4 VA: 0x249C3A4
	private static ulong RotateRight(ulong x, int n) { }

	// RVA: 0x249C314 Offset: 0x249C314 VA: 0x249C314
	private static ulong Ch(ulong x, ulong y, ulong z) { }

	// RVA: 0x249C390 Offset: 0x249C390 VA: 0x249C390
	private static ulong Maj(ulong x, ulong y, ulong z) { }

	// RVA: 0x249C324 Offset: 0x249C324 VA: 0x249C324
	private static ulong Sigma_0(ulong x) { }

	// RVA: 0x249C2A8 Offset: 0x249C2A8 VA: 0x249C2A8
	private static ulong Sigma_1(ulong x) { }

	// RVA: 0x249C3AC Offset: 0x249C3AC VA: 0x249C3AC
	private static ulong sigma_0(ulong x) { }

	// RVA: 0x249C418 Offset: 0x249C418 VA: 0x249C418
	private static ulong sigma_1(ulong x) { }

	// RVA: 0x249C1F0 Offset: 0x249C1F0 VA: 0x249C1F0
	private static void SHA384Expand(ulong* x) { }

	// RVA: 0x249C484 Offset: 0x249C484 VA: 0x249C484
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91628 Offset: 0xD91628 VA: 0xD91628
