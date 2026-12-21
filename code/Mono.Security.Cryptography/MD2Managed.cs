// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2173-2207

internal class MD2Managed : MD2 // TypeDefIndex: 64
{
	// Fields
	private byte[] state; // 0x28
	private byte[] checksum; // 0x30
	private byte[] buffer; // 0x38
	private int count; // 0x40
	private byte[] x; // 0x48
	private static readonly byte[] PI_SUBST; // 0x0

	// Methods

	// RVA: 0x21DBC90 Offset: 0x21DBC90 VA: 0x21DBC90
	private byte[] Padding(int nLength) { }

	// RVA: 0x21DBBE4 Offset: 0x21DBBE4 VA: 0x21DBBE4
	public void .ctor() { }

	// RVA: 0x21DBD3C Offset: 0x21DBD3C VA: 0x21DBD3C Slot: 18
	public override void Initialize() { }

	// RVA: 0x21DBDA8 Offset: 0x21DBDA8 VA: 0x21DBDA8 Slot: 19
	protected override void HashCore(byte[] array, int ibStart, int cbSize) { }

	// RVA: 0x21DC10C Offset: 0x21DC10C VA: 0x21DC10C Slot: 20
	protected override byte[] HashFinal() { }

	// RVA: 0x21DBE7C Offset: 0x21DBE7C VA: 0x21DBE7C
	private void MD2Transform(byte[] state, byte[] checksum, byte[] block, int index) { }

	// RVA: 0x21DC204 Offset: 0x21DC204 VA: 0x21DC204
	private static void .cctor() { }
}

// Namespace: Mono.Security.Cryptography
