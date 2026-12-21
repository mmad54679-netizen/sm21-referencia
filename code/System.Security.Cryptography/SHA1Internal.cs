// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86552-86593

internal class SHA1Internal // TypeDefIndex: 1052
{
	// Fields
	private const int BLOCK_SIZE_BYTES = 64;
	private uint[] _H; // 0x10
	private ulong count; // 0x18
	private byte[] _ProcessingBuffer; // 0x20
	private int _ProcessingBufferCount; // 0x28
	private uint[] buff; // 0x30

	// Methods

	// RVA: 0x2498184 Offset: 0x2498184 VA: 0x2498184
	public void .ctor() { }

	// RVA: 0x24982BC Offset: 0x24982BC VA: 0x24982BC
	public void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x24983E0 Offset: 0x24983E0 VA: 0x24983E0
	public byte[] HashFinal() { }

	// RVA: 0x24984EC Offset: 0x24984EC VA: 0x24984EC
	public void Initialize() { }

	// RVA: 0x24985B0 Offset: 0x24985B0 VA: 0x24985B0
	private void ProcessBlock(byte[] inputBuffer, uint inputOffset) { }

	// RVA: 0x2498C8C Offset: 0x2498C8C VA: 0x2498C8C
	private static void InitialiseBuff(uint[] buff, byte[] input, uint inputOffset) { }

	// RVA: 0x2499374 Offset: 0x2499374 VA: 0x2499374
	private static void FillBuff(uint[] buff) { }

	// RVA: 0x2498AD4 Offset: 0x2498AD4 VA: 0x2498AD4
	private void ProcessFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x24995B4 Offset: 0x24995B4 VA: 0x24995B4
	internal void AddLength(ulong length, byte[] buffer, int position) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91754 Offset: 0xD91754 VA: 0xD91754
