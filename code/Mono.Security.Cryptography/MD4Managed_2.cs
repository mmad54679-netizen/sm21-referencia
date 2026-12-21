// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 172238-172295

public class MD4Managed : MD4 // TypeDefIndex: 1664
{
	// Fields
	private uint[] state; // 0x28
	private byte[] buffer; // 0x30
	private uint[] count; // 0x38
	private uint[] x; // 0x40
	private byte[] digest; // 0x48

	// Methods

	// RVA: 0x256C074 Offset: 0x256C074 VA: 0x256C074
	public void .ctor() { }

	// RVA: 0x256C140 Offset: 0x256C140 VA: 0x256C140 Slot: 18
	public override void Initialize() { }

	// RVA: 0x256C238 Offset: 0x256C238 VA: 0x256C238 Slot: 19
	protected override void HashCore(byte[] array, int ibStart, int cbSize) { }

	// RVA: 0x256CA00 Offset: 0x256CA00 VA: 0x256CA00 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x256CC18 Offset: 0x256CC18 VA: 0x256CC18
	private byte[] Padding(int nLength) { }

	// RVA: 0x256CCA0 Offset: 0x256CCA0 VA: 0x256CCA0
	private uint F(uint x, uint y, uint z) { }

	// RVA: 0x256CCB0 Offset: 0x256CCB0 VA: 0x256CCB0
	private uint G(uint x, uint y, uint z) { }

	// RVA: 0x256CCC4 Offset: 0x256CCC4 VA: 0x256CCC4
	private uint H(uint x, uint y, uint z) { }

	// RVA: 0x256CCD0 Offset: 0x256CCD0 VA: 0x256CCD0
	private uint ROL(uint x, byte n) { }

	// RVA: 0x256CCDC Offset: 0x256CCDC VA: 0x256CCDC
	private void FF(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	// RVA: 0x256CD04 Offset: 0x256CD04 VA: 0x256CD04
	private void GG(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	// RVA: 0x256CD3C Offset: 0x256CD3C VA: 0x256CD3C
	private void HH(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	// RVA: 0x256CB14 Offset: 0x256CB14 VA: 0x256CB14
	private void Encode(byte[] output, uint[] input) { }

	// RVA: 0x256CD6C Offset: 0x256CD6C VA: 0x256CD6C
	private void Decode(uint[] output, byte[] input, int index) { }

	// RVA: 0x256C37C Offset: 0x256C37C VA: 0x256C37C
	private void MD4Transform(uint[] state, byte[] block, int index) { }
}

// Namespace: Mono.Security.Cryptography
