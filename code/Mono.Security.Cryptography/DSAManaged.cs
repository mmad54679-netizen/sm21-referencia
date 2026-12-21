// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2659-2746

internal class DSAManaged : DSA // TypeDefIndex: 75
{
	// Fields
	private bool keypairGenerated; // 0x20
	private bool m_disposed; // 0x21
	private BigInteger p; // 0x28
	private BigInteger q; // 0x30
	private BigInteger g; // 0x38
	private BigInteger x; // 0x40
	private BigInteger y; // 0x48
	private BigInteger j; // 0x50
	private BigInteger seed; // 0x58
	private int counter; // 0x60
	private bool j_missing; // 0x64
	private RandomNumberGenerator rng; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xD95BD0 Offset: 0xD95BD0 VA: 0xD95BD0
	private DSAManaged.KeyGeneratedEventHandler KeyGenerated; // 0x70

	// Properties
	private RandomNumberGenerator Random { get; }
	public override int KeySize { get; }
	public override string KeyExchangeAlgorithm { get; }
	public bool PublicOnly { get; }
	public override string SignatureAlgorithm { get; }

	// Methods

	// RVA: 0x21D816C Offset: 0x21D816C VA: 0x21D816C
	public void .ctor(int dwKeySize) { }

	// RVA: 0x21D8250 Offset: 0x21D8250 VA: 0x21D8250 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x21D82C4 Offset: 0x21D82C4 VA: 0x21D82C4
	private void Generate() { }

	// RVA: 0x21D88D8 Offset: 0x21D88D8 VA: 0x21D88D8
	private void GenerateKeyPair() { }

	// RVA: 0x21D8DD4 Offset: 0x21D8DD4 VA: 0x21D8DD4
	private void add(byte[] a, byte[] b, int value) { }

	// RVA: 0x21D8314 Offset: 0x21D8314 VA: 0x21D8314
	private void GenerateParams(int keyLength) { }

	// RVA: 0x21D8E88 Offset: 0x21D8E88 VA: 0x21D8E88
	private RandomNumberGenerator get_Random() { }

	// RVA: 0x21D8EB4 Offset: 0x21D8EB4 VA: 0x21D8EB4 Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x21D8EE0 Offset: 0x21D8EE0 VA: 0x21D8EE0 Slot: 10
	public override string get_KeyExchangeAlgorithm() { }

	// RVA: 0x21D8EE8 Offset: 0x21D8EE8 VA: 0x21D8EE8
	public bool get_PublicOnly() { }

	// RVA: 0x21D8F70 Offset: 0x21D8F70 VA: 0x21D8F70 Slot: 9
	public override string get_SignatureAlgorithm() { }

	// RVA: 0x21D8FB8 Offset: 0x21D8FB8 VA: 0x21D8FB8
	private byte[] NormalizeArray(byte[] array) { }

	// RVA: 0x21D906C Offset: 0x21D906C VA: 0x21D906C Slot: 21
	public override DSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x21D9314 Offset: 0x21D9314 VA: 0x21D9314 Slot: 22
	public override void ImportParameters(DSAParameters parameters) { }

	// RVA: 0x21D95E8 Offset: 0x21D95E8 VA: 0x21D95E8 Slot: 13
	public override byte[] CreateSignature(byte[] rgbHash) { }

	// RVA: 0x21D9934 Offset: 0x21D9934 VA: 0x21D9934 Slot: 14
	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }

	// RVA: 0x21D9E0C Offset: 0x21D9E0C VA: 0x21D9E0C Slot: 5
	protected override void Dispose(bool disposing) { }

	[CompilerGeneratedAttribute] // RVA: 0xD970B0 Offset: 0xD970B0 VA: 0xD970B0
	// RVA: 0x21DA054 Offset: 0x21DA054 VA: 0x21DA054
	public void add_KeyGenerated(DSAManaged.KeyGeneratedEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD970C0 Offset: 0xD970C0 VA: 0xD970C0
	// RVA: 0x21DA0F8 Offset: 0x21DA0F8 VA: 0x21DA0F8
	public void remove_KeyGenerated(DSAManaged.KeyGeneratedEventHandler value) { }
}

// Namespace: 
