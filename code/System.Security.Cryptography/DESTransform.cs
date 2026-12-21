// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86173-86221

internal class DESTransform : SymmetricTransform // TypeDefIndex: 1043
{
	// Fields
	internal static readonly int KEY_BIT_SIZE; // 0x0
	internal static readonly int KEY_BYTE_SIZE; // 0x4
	internal static readonly int BLOCK_BIT_SIZE; // 0x8
	internal static readonly int BLOCK_BYTE_SIZE; // 0xC
	private byte[] keySchedule; // 0x58
	private byte[] byteBuff; // 0x60
	private uint[] dwordBuff; // 0x68
	private static readonly uint[] spBoxes; // 0x10
	private static readonly byte[] PC1; // 0x18
	private static readonly byte[] leftRotTotal; // 0x20
	private static readonly byte[] PC2; // 0x28
	internal static readonly uint[] ipTab; // 0x30
	internal static readonly uint[] fpTab; // 0x38

	// Methods

	// RVA: 0x22CDB10 Offset: 0x22CDB10 VA: 0x22CDB10
	internal void .ctor(SymmetricAlgorithm symmAlgo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x22CE520 Offset: 0x22CE520 VA: 0x22CE520
	private uint CipherFunct(uint r, int n) { }

	// RVA: 0x22CE768 Offset: 0x22CE768 VA: 0x22CE768
	internal static void Permutation(byte[] input, byte[] output, uint[] permTab, bool preSwap) { }

	// RVA: 0x22CEAB8 Offset: 0x22CEAB8 VA: 0x22CEAB8
	private static void BSwap(byte[] byteBuff) { }

	// RVA: 0x22CE120 Offset: 0x22CE120 VA: 0x22CE120
	internal void SetKey(byte[] key) { }

	// RVA: 0x22CEB3C Offset: 0x22CEB3C VA: 0x22CEB3C
	public void ProcessBlock(byte[] input, byte[] output) { }

	// RVA: 0x22CEEF4 Offset: 0x22CEEF4 VA: 0x22CEEF4 Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x22CE02C Offset: 0x22CE02C VA: 0x22CE02C
	internal static byte[] GetStrongKey() { }

	// RVA: 0x22CEFA8 Offset: 0x22CEFA8 VA: 0x22CEFA8
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD916DC Offset: 0xD916DC VA: 0xD916DC
