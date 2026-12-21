// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2463-2544

internal class RSAManaged : RSA // TypeDefIndex: 72
{
	// Fields
	private bool isCRTpossible; // 0x20
	private bool keyBlinding; // 0x21
	private bool keypairGenerated; // 0x22
	private bool m_disposed; // 0x23
	private BigInteger d; // 0x28
	private BigInteger p; // 0x30
	private BigInteger q; // 0x38
	private BigInteger dp; // 0x40
	private BigInteger dq; // 0x48
	private BigInteger qInv; // 0x50
	private BigInteger n; // 0x58
	private BigInteger e; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xD95BC0 Offset: 0xD95BC0 VA: 0xD95BC0
	private RSAManaged.KeyGeneratedEventHandler KeyGenerated; // 0x68

	// Properties
	public override int KeySize { get; }
	public override string KeyExchangeAlgorithm { get; }
	public bool PublicOnly { get; }
	public override string SignatureAlgorithm { get; }
	public bool IsCrtPossible { get; }

	// Methods

	// RVA: 0x21DFB78 Offset: 0x21DFB78 VA: 0x21DFB78
	public void .ctor(int keySize) { }

	// RVA: 0x21DFC6C Offset: 0x21DFC6C VA: 0x21DFC6C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x21DFCE0 Offset: 0x21DFCE0 VA: 0x21DFCE0
	private void GenerateKeyPair() { }

	// RVA: 0x21E03BC Offset: 0x21E03BC VA: 0x21E03BC Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x21E0488 Offset: 0x21E0488 VA: 0x21E0488 Slot: 10
	public override string get_KeyExchangeAlgorithm() { }

	// RVA: 0x21E04D0 Offset: 0x21E04D0 VA: 0x21E04D0
	public bool get_PublicOnly() { }

	// RVA: 0x21E059C Offset: 0x21E059C VA: 0x21E059C Slot: 9
	public override string get_SignatureAlgorithm() { }

	// RVA: 0x21E05E4 Offset: 0x21E05E4 VA: 0x21E05E4 Slot: 22
	public override byte[] DecryptValue(byte[] rgb) { }

	// RVA: 0x21E0A44 Offset: 0x21E0A44 VA: 0x21E0A44 Slot: 23
	public override byte[] EncryptValue(byte[] rgb) { }

	// RVA: 0x21E0B60 Offset: 0x21E0B60 VA: 0x21E0B60 Slot: 24
	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x21E0ED0 Offset: 0x21E0ED0 VA: 0x21E0ED0 Slot: 25
	public override void ImportParameters(RSAParameters parameters) { }

	// RVA: 0x21E13D8 Offset: 0x21E13D8 VA: 0x21E13D8 Slot: 5
	protected override void Dispose(bool disposing) { }

	[CompilerGeneratedAttribute] // RVA: 0xD97090 Offset: 0xD97090 VA: 0xD97090
	// RVA: 0x21E1664 Offset: 0x21E1664 VA: 0x21E1664
	public void add_KeyGenerated(RSAManaged.KeyGeneratedEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD970A0 Offset: 0xD970A0 VA: 0xD970A0
	// RVA: 0x21E1708 Offset: 0x21E1708 VA: 0x21E1708
	public void remove_KeyGenerated(RSAManaged.KeyGeneratedEventHandler value) { }

	// RVA: 0x21E17AC Offset: 0x21E17AC VA: 0x21E17AC Slot: 12
	public override string ToXmlString(bool includePrivateParameters) { }

	// RVA: 0x21E1D7C Offset: 0x21E1D7C VA: 0x21E1D7C
	public bool get_IsCrtPossible() { }

	// RVA: 0x21E0980 Offset: 0x21E0980 VA: 0x21E0980
	private byte[] GetPaddedValue(BigInteger value, int length) { }
}

// Namespace: 
