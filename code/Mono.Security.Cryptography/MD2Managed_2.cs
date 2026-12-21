// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 172191-172225

public class MD2Managed : MD2 // TypeDefIndex: 1662
{
	// Fields
	private byte[] state; // 0x28
	private byte[] checksum; // 0x30
	private byte[] buffer; // 0x38
	private int count; // 0x40
	private byte[] x; // 0x48
	private static readonly byte[] PI_SUBST; // 0x0

	// Methods

	// RVA: 0x256BA00 Offset: 0x256BA00 VA: 0x256BA00
	private byte[] Padding(int nLength) { }

	// RVA: 0x256B954 Offset: 0x256B954 VA: 0x256B954
	public void .ctor() { }

	// RVA: 0x256BAAC Offset: 0x256BAAC VA: 0x256BAAC Slot: 18
	public override void Initialize() { }

	// RVA: 0x256BB18 Offset: 0x256BB18 VA: 0x256BB18 Slot: 19
	protected override void HashCore(byte[] array, int ibStart, int cbSize) { }

	// RVA: 0x256BE7C Offset: 0x256BE7C VA: 0x256BE7C Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x256BBEC Offset: 0x256BBEC VA: 0x256BBEC
	private void MD2Transform(byte[] state, byte[] checksum, byte[] block, int index) { }

	// RVA: 0x256BF74 Offset: 0x256BF74 VA: 0x256BF74
	private static void .cctor() { }
}

// Namespace: Mono.Security.Cryptography
