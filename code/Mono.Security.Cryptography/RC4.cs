// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2435-2462

internal abstract class RC4 : SymmetricAlgorithm // TypeDefIndex: 71
{
	// Fields
	private static KeySizes[] s_legalBlockSizes; // 0x0
	private static KeySizes[] s_legalKeySizes; // 0x8

	// Properties
	public override byte[] IV { get; set; }

	// Methods

	// RVA: 0x21D531C Offset: 0x21D531C VA: 0x21D531C
	public void .ctor() { }

	// RVA: 0x21DF980 Offset: 0x21DF980 VA: 0x21DF980 Slot: 10
	public override byte[] get_IV() { }

	// RVA: 0x21DF9CC Offset: 0x21DF9CC VA: 0x21DF9CC Slot: 11
	public override void set_IV(byte[] value) { }

	// RVA: 0x21DF9D0 Offset: 0x21DF9D0 VA: 0x21DF9D0
	public static RC4 Create() { }

	// RVA: 0x21DFA28 Offset: 0x21DFA28 VA: 0x21DFA28
	private static void .cctor() { }
}

// Namespace: Mono.Security.Cryptography
