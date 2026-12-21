// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2220-2277

internal class MD4Managed : MD4 // TypeDefIndex: 66
{
	// Fields
	private uint[] state; // 0x28
	private byte[] buffer; // 0x30
	private uint[] count; // 0x38
	private uint[] x; // 0x40
	private byte[] digest; // 0x48

	// Methods

	// RVA: 0x21DC304 Offset: 0x21DC304 VA: 0x21DC304
	public void .ctor() { }

	// RVA: 0x21DC3D0 Offset: 0x21DC3D0 VA: 0x21DC3D0 Slot: 18
	public override void Initialize() { }

	// RVA: 0x21DC4C8 Offset: 0x21DC4C8 VA: 0x21DC4C8 Slot: 19
	protected override void HashCore(byte[] array, int ibStart, int cbSize) { }

	// RVA: 0x21DCC90 Offset: 0x21DCC90 VA: 0x21DCC90 Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x21DCEA8 Offset: 0x21DCEA8 VA: 0x21DCEA8
	private byte[] Padding(int nLength) { }

	// RVA: 0x21DCF30 Offset: 0x21DCF30 VA: 0x21DCF30
	private uint F(uint x, uint y, uint z) { }

	// RVA: 0x21DCF40 Offset: 0x21DCF40 VA: 0x21DCF40
	private uint G(uint x, uint y, uint z) { }

	// RVA: 0x21DCF54 Offset: 0x21DCF54 VA: 0x21DCF54
	private uint H(uint x, uint y, uint z) { }

	// RVA: 0x21DCF60 Offset: 0x21DCF60 VA: 0x21DCF60
	private uint ROL(uint x, byte n) { }

	// RVA: 0x21DCF6C Offset: 0x21DCF6C VA: 0x21DCF6C
	private void FF(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	// RVA: 0x21DCF94 Offset: 0x21DCF94 VA: 0x21DCF94
	private void GG(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	// RVA: 0x21DCFCC Offset: 0x21DCFCC VA: 0x21DCFCC
	private void HH(ref uint a, uint b, uint c, uint d, uint x, byte s) { }

	// RVA: 0x21DCDA4 Offset: 0x21DCDA4 VA: 0x21DCDA4
	private void Encode(byte[] output, uint[] input) { }

	// RVA: 0x21DCFFC Offset: 0x21DCFFC VA: 0x21DCFFC
	private void Decode(uint[] output, byte[] input, int index) { }

	// RVA: 0x21DC60C Offset: 0x21DC60C VA: 0x21DC60C
	private void MD4Transform(uint[] state, byte[] block, int index) { }
}

// Namespace: Mono.Security.Cryptography
