// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86379-86423

public sealed class MD5CryptoServiceProvider : MD5 // TypeDefIndex: 1047
{
	// Fields
	private const int BLOCK_SIZE_BYTES = 64;
	private uint[] _H; // 0x28
	private uint[] buff; // 0x30
	private ulong count; // 0x38
	private byte[] _ProcessingBuffer; // 0x40
	private int _ProcessingBufferCount; // 0x48
	private static readonly uint[] K; // 0x0

	// Methods

	// RVA: 0x22D3E1C Offset: 0x22D3E1C VA: 0x22D3E1C
	public void .ctor() { }

	// RVA: 0x22D57E4 Offset: 0x22D57E4 VA: 0x22D57E4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x22D585C Offset: 0x22D585C VA: 0x22D585C Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x22D58EC Offset: 0x22D58EC VA: 0x22D58EC Slot: 19
	protected override void HashCore(byte[] rgb, int ibStart, int cbSize) { }

	// RVA: 0x22D66A8 Offset: 0x22D66A8 VA: 0x22D66A8 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x22D694C Offset: 0x22D694C VA: 0x22D694C Slot: 18
	public override void Initialize() { }

	// RVA: 0x22D59F0 Offset: 0x22D59F0 VA: 0x22D59F0
	private void ProcessBlock(byte[] inputBuffer, int inputOffset) { }

	// RVA: 0x22D6798 Offset: 0x22D6798 VA: 0x22D6798
	private void ProcessFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x22D69F0 Offset: 0x22D69F0 VA: 0x22D69F0
	internal void AddLength(ulong length, byte[] buffer, int position) { }

	// RVA: 0x22D6AEC Offset: 0x22D6AEC VA: 0x22D6AEC
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
