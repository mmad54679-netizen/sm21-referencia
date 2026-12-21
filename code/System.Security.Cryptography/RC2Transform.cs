// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86424-86447

internal class RC2Transform : SymmetricTransform // TypeDefIndex: 1048
{
	// Fields
	private ushort R0; // 0x58
	private ushort R1; // 0x5A
	private ushort R2; // 0x5C
	private ushort R3; // 0x5E
	private ushort[] K; // 0x60
	private int j; // 0x68
	private static readonly byte[] pitable; // 0x0

	// Methods

	// RVA: 0x22D8758 Offset: 0x22D8758 VA: 0x22D8758
	public void .ctor(RC2 rc2Algo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x22D8FEC Offset: 0x22D8FEC VA: 0x22D8FEC Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x22D9928 Offset: 0x22D9928 VA: 0x22D9928
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
