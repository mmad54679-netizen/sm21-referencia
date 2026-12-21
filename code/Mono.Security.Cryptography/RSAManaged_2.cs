// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 172405-172443

public class RSAManaged : RSA // TypeDefIndex: 1669
{
	// Fields
	private bool isCRTpossible; // 0x20
	private bool keypairGenerated; // 0x21
	private bool m_disposed; // 0x22
	private BigInteger d; // 0x28
	private BigInteger p; // 0x30
	private BigInteger q; // 0x38
	private BigInteger dp; // 0x40
	private BigInteger dq; // 0x48
	private BigInteger qInv; // 0x50
	private BigInteger n; // 0x58
	private BigInteger e; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xD9D26C Offset: 0xD9D26C VA: 0xD9D26C
	private RSAManaged.KeyGeneratedEventHandler KeyGenerated; // 0x68

	// Properties
	public bool PublicOnly { get; }

	// Methods

	// RVA: 0x256E330 Offset: 0x256E330 VA: 0x256E330
	private void GenerateKeyPair() { }

	// RVA: 0x256E9C0 Offset: 0x256E9C0 VA: 0x256E9C0
	public bool get_PublicOnly() { }

	// RVA: 0x256EA84 Offset: 0x256EA84 VA: 0x256EA84 Slot: 24
	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x256EE84 Offset: 0x256EE84 VA: 0x256EE84 Slot: 25
	public override void ImportParameters(RSAParameters parameters) { }

	// RVA: 0x256EDC4 Offset: 0x256EDC4 VA: 0x256EDC4
	private byte[] GetPaddedValue(BigInteger value, int length) { }
}

// Namespace: 
