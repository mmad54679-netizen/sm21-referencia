// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84890-85062

public sealed class RSACryptoServiceProvider : RSA, ICspAsymmetricAlgorithm // TypeDefIndex: 1014
{
	// Fields
	private static CspProviderFlags s_UseMachineKeyStore; // 0x0
	private const int PROV_RSA_FULL = 1;
	private const int AT_KEYEXCHANGE = 1;
	private const int AT_SIGNATURE = 2;
	private KeyPairPersistence store; // 0x20
	private bool persistKey; // 0x28
	private bool persisted; // 0x29
	private bool privateKeyExportable; // 0x2A
	private bool m_disposed; // 0x2B
	private RSAManaged rsa; // 0x30

	// Properties
	public override string SignatureAlgorithm { get; }
	public static bool UseMachineKeyStore { get; set; }
	public override string KeyExchangeAlgorithm { get; }
	public override int KeySize { get; }
	public bool PersistKeyInCsp { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C980 Offset: 0xD9C980 VA: 0xD9C980
	public bool PublicOnly { get; }
	[ComVisibleAttribute] // RVA: 0xD9C994 Offset: 0xD9C994 VA: 0xD9C994
	public CspKeyContainerInfo CspKeyContainerInfo { get; }

	// Methods

	// RVA: 0x248E29C Offset: 0x248E29C VA: 0x248E29C Slot: 9
	public override string get_SignatureAlgorithm() { }

	// RVA: 0x248E2E4 Offset: 0x248E2E4 VA: 0x248E2E4
	public static bool get_UseMachineKeyStore() { }

	// RVA: 0x248E358 Offset: 0x248E358 VA: 0x248E358
	public static void set_UseMachineKeyStore(bool value) { }

	// RVA: 0x248E3CC Offset: 0x248E3CC VA: 0x248E3CC Slot: 17
	protected override byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x248E41C Offset: 0x248E41C VA: 0x248E41C Slot: 18
	protected override byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x248E454 Offset: 0x248E454 VA: 0x248E454
	private static int GetAlgorithmId(HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x248E5D0 Offset: 0x248E5D0 VA: 0x248E5D0 Slot: 13
	public override byte[] Encrypt(byte[] data, RSAEncryptionPadding padding) { }

	// RVA: 0x248E918 Offset: 0x248E918 VA: 0x248E918 Slot: 14
	public override byte[] Decrypt(byte[] data, RSAEncryptionPadding padding) { }

	// RVA: 0x248ED48 Offset: 0x248ED48 VA: 0x248ED48 Slot: 15
	public override byte[] SignHash(byte[] hash, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248F048 Offset: 0x248F048 VA: 0x248F048 Slot: 16
	public override bool VerifyHash(byte[] hash, byte[] signature, HashAlgorithmName hashAlgorithm, RSASignaturePadding padding) { }

	// RVA: 0x248E89C Offset: 0x248E89C VA: 0x248E89C
	private static Exception PaddingModeNotSupported() { }

	// RVA: 0x248CC14 Offset: 0x248CC14 VA: 0x248CC14
	public void .ctor() { }

	// RVA: 0x248F344 Offset: 0x248F344 VA: 0x248F344
	public void .ctor(CspParameters parameters) { }

	// RVA: 0x248F308 Offset: 0x248F308 VA: 0x248F308
	public void .ctor(int dwKeySize) { }

	// RVA: 0x248F350 Offset: 0x248F350 VA: 0x248F350
	public void .ctor(int dwKeySize, CspParameters parameters) { }

	// RVA: 0x248F3BC Offset: 0x248F3BC VA: 0x248F3BC
	private void Common(int dwKeySize, bool parameters) { }

	// RVA: 0x248F5B8 Offset: 0x248F5B8 VA: 0x248F5B8
	private void Common(CspParameters p) { }

	// RVA: 0x248F6D4 Offset: 0x248F6D4 VA: 0x248F6D4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x248F748 Offset: 0x248F748 VA: 0x248F748 Slot: 10
	public override string get_KeyExchangeAlgorithm() { }

	// RVA: 0x248F790 Offset: 0x248F790 VA: 0x248F790 Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x248F7B0 Offset: 0x248F7B0 VA: 0x248F7B0
	public bool get_PersistKeyInCsp() { }

	// RVA: 0x248F7B8 Offset: 0x248F7B8 VA: 0x248F7B8
	public void set_PersistKeyInCsp(bool value) { }

	// RVA: 0x248F854 Offset: 0x248F854 VA: 0x248F854
	public bool get_PublicOnly() { }

	// RVA: 0x248EB20 Offset: 0x248EB20 VA: 0x248EB20
	public byte[] Decrypt(byte[] rgb, bool fOAEP) { }

	// RVA: 0x248FA20 Offset: 0x248FA20 VA: 0x248FA20 Slot: 22
	public override byte[] DecryptValue(byte[] rgb) { }

	// RVA: 0x248E7EC Offset: 0x248E7EC VA: 0x248E7EC
	public byte[] Encrypt(byte[] rgb, bool fOAEP) { }

	// RVA: 0x248FC88 Offset: 0x248FC88 VA: 0x248FC88 Slot: 23
	public override byte[] EncryptValue(byte[] rgb) { }

	// RVA: 0x248FCAC Offset: 0x248FCAC VA: 0x248FCAC Slot: 24
	public override RSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x248FE3C Offset: 0x248FE3C VA: 0x248FE3C Slot: 25
	public override void ImportParameters(RSAParameters parameters) { }

	// RVA: 0x248FE94 Offset: 0x248FE94 VA: 0x248FE94
	private HashAlgorithm GetHash(object halg) { }

	// RVA: 0x2490084 Offset: 0x2490084 VA: 0x2490084
	private HashAlgorithm GetHashFromString(string name) { }

	// RVA: 0x249031C Offset: 0x249031C VA: 0x249031C
	public byte[] SignData(byte[] buffer, object halg) { }

	// RVA: 0x2490484 Offset: 0x2490484 VA: 0x2490484
	public byte[] SignData(Stream inputStream, object halg) { }

	// RVA: 0x24903C0 Offset: 0x24903C0 VA: 0x24903C0
	public byte[] SignData(byte[] buffer, int offset, int count, object halg) { }

	// RVA: 0x24901C0 Offset: 0x24901C0 VA: 0x24901C0
	private string GetHashNameFromOID(string oid) { }

	// RVA: 0x2490530 Offset: 0x2490530 VA: 0x2490530
	public byte[] SignHash(byte[] rgbHash, string str) { }

	// RVA: 0x248EF98 Offset: 0x248EF98 VA: 0x248EF98
	private byte[] SignHash(byte[] rgbHash, int calgHash) { }

	// RVA: 0x249061C Offset: 0x249061C VA: 0x249061C
	private static HashAlgorithm InternalHashToHashAlgorithm(int calgHash) { }

	// RVA: 0x249085C Offset: 0x249085C VA: 0x249085C
	public bool VerifyData(byte[] buffer, object halg, byte[] signature) { }

	// RVA: 0x2490978 Offset: 0x2490978 VA: 0x2490978
	public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature) { }

	// RVA: 0x248F248 Offset: 0x248F248 VA: 0x248F248
	private bool VerifyHash(byte[] rgbHash, int calgHash, byte[] rgbSignature) { }

	// RVA: 0x2490A94 Offset: 0x2490A94 VA: 0x2490A94 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x248F7CC Offset: 0x248F7CC VA: 0x248F7CC
	private void OnKeyGenerated(object sender, EventArgs e) { }

	// RVA: 0x2490AF4 Offset: 0x2490AF4 VA: 0x2490AF4 Slot: 28
	public CspKeyContainerInfo get_CspKeyContainerInfo() { }

	[ComVisibleAttribute] // RVA: 0xD9A908 Offset: 0xD9A908 VA: 0xD9A908
	// RVA: 0x2490B74 Offset: 0x2490B74 VA: 0x2490B74 Slot: 26
	public byte[] ExportCspBlob(bool includePrivateParameters) { }

	[ComVisibleAttribute] // RVA: 0xD9A91C Offset: 0xD9A91C VA: 0xD9A91C
	// RVA: 0x2490C04 Offset: 0x2490C04 VA: 0x2490C04 Slot: 27
	public void ImportCspBlob(byte[] keyBlob) { }

	// RVA: 0x2490EF8 Offset: 0x2490EF8 VA: 0x2490EF8
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91560 Offset: 0xD91560 VA: 0xD91560
