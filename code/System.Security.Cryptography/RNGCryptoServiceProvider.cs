// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86448-86500

public sealed class RNGCryptoServiceProvider : RandomNumberGenerator // TypeDefIndex: 1049
{
	// Fields
	private static object _lock; // 0x0
	private IntPtr _handle; // 0x10

	// Methods

	// RVA: 0x248C410 Offset: 0x248C410 VA: 0x248C410
	private static void .cctor() { }

	// RVA: 0x248C488 Offset: 0x248C488 VA: 0x248C488
	public void .ctor() { }

	// RVA: 0x248C5B4 Offset: 0x248C5B4 VA: 0x248C5B4
	public void .ctor(byte[] rgb) { }

	// RVA: 0x248C63C Offset: 0x248C63C VA: 0x248C63C
	public void .ctor(CspParameters cspParams) { }

	// RVA: 0x248C6B8 Offset: 0x248C6B8 VA: 0x248C6B8
	public void .ctor(string str) { }

	// RVA: 0x248C510 Offset: 0x248C510 VA: 0x248C510
	private void Check() { }

	// RVA: 0x248C484 Offset: 0x248C484 VA: 0x248C484
	private static bool RngOpen() { }

	// RVA: 0x248C50C Offset: 0x248C50C VA: 0x248C50C
	private static IntPtr RngInitialize(byte[] seed) { }

	// RVA: 0x248C798 Offset: 0x248C798 VA: 0x248C798
	private static IntPtr RngGetBytes(IntPtr handle, byte[] data) { }

	// RVA: 0x248C79C Offset: 0x248C79C VA: 0x248C79C
	private static void RngClose(IntPtr handle) { }

	// RVA: 0x248C7A0 Offset: 0x248C7A0 VA: 0x248C7A0 Slot: 6
	public override void GetBytes(byte[] data) { }

	// RVA: 0x248C944 Offset: 0x248C944 VA: 0x248C944 Slot: 8
	public override void GetNonZeroBytes(byte[] data) { }

	// RVA: 0x248CAC0 Offset: 0x248CAC0 VA: 0x248CAC0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x248CB90 Offset: 0x248CB90 VA: 0x248CB90 Slot: 5
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9172C Offset: 0xD9172C VA: 0xD9172C
