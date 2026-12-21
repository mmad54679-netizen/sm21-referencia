// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86222-86348

public sealed class DSACryptoServiceProvider : DSA, ICspAsymmetricAlgorithm // TypeDefIndex: 1044
{
	// Fields
	private const int PROV_DSS_DH = 13;
	private KeyPairPersistence store; // 0x20
	private bool persistKey; // 0x28
	private bool persisted; // 0x29
	private bool privateKeyExportable; // 0x2A
	private bool m_disposed; // 0x2B
	private DSAManaged dsa; // 0x30
	private static bool useMachineKeyStore; // 0x0

	// Properties
	public override string KeyExchangeAlgorithm { get; }
	public override int KeySize { get; }
	public bool PersistKeyInCsp { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C9E0 Offset: 0xD9C9E0 VA: 0xD9C9E0
	public bool PublicOnly { get; }
	public override string SignatureAlgorithm { get; }
	public static bool UseMachineKeyStore { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C9F4 Offset: 0xD9C9F4 VA: 0xD9C9F4
	[MonoTODOAttribute] // RVA: 0xD9C9F4 Offset: 0xD9C9F4 VA: 0xD9C9F4
	public CspKeyContainerInfo CspKeyContainerInfo { get; }

	// Methods

	// RVA: 0x22CF1F8 Offset: 0x22CF1F8 VA: 0x22CF1F8
	public void .ctor() { }

	// RVA: 0x22D04E8 Offset: 0x22D04E8 VA: 0x22D04E8
	public void .ctor(CspParameters parameters) { }

	// RVA: 0x22D04AC Offset: 0x22D04AC VA: 0x22D04AC
	public void .ctor(int dwKeySize) { }

	// RVA: 0x22D04F4 Offset: 0x22D04F4 VA: 0x22D04F4
	public void .ctor(int dwKeySize, CspParameters parameters) { }

	// RVA: 0x22D0560 Offset: 0x22D0560 VA: 0x22D0560
	private void Common(int dwKeySize, bool parameters) { }

	// RVA: 0x22D0740 Offset: 0x22D0740 VA: 0x22D0740
	private void Common(CspParameters parameters) { }

	// RVA: 0x22D0804 Offset: 0x22D0804 VA: 0x22D0804 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x22D0878 Offset: 0x22D0878 VA: 0x22D0878 Slot: 10
	public override string get_KeyExchangeAlgorithm() { }

	// RVA: 0x22D0880 Offset: 0x22D0880 VA: 0x22D0880 Slot: 6
	public override int get_KeySize() { }

	// RVA: 0x22D08A0 Offset: 0x22D08A0 VA: 0x22D08A0
	public bool get_PersistKeyInCsp() { }

	// RVA: 0x22D08A8 Offset: 0x22D08A8 VA: 0x22D08A8
	public void set_PersistKeyInCsp(bool value) { }

	// RVA: 0x22D08B4 Offset: 0x22D08B4 VA: 0x22D08B4
	public bool get_PublicOnly() { }

	// RVA: 0x22D08D0 Offset: 0x22D08D0 VA: 0x22D08D0 Slot: 9
	public override string get_SignatureAlgorithm() { }

	// RVA: 0x22D0918 Offset: 0x22D0918 VA: 0x22D0918
	public static bool get_UseMachineKeyStore() { }

	// RVA: 0x22D0968 Offset: 0x22D0968 VA: 0x22D0968
	public static void set_UseMachineKeyStore(bool value) { }

	// RVA: 0x22D09C0 Offset: 0x22D09C0 VA: 0x22D09C0 Slot: 21
	public override DSAParameters ExportParameters(bool includePrivateParameters) { }

	// RVA: 0x22D0A88 Offset: 0x22D0A88 VA: 0x22D0A88 Slot: 22
	public override void ImportParameters(DSAParameters parameters) { }

	// RVA: 0x22D0AE0 Offset: 0x22D0AE0 VA: 0x22D0AE0 Slot: 13
	public override byte[] CreateSignature(byte[] rgbHash) { }

	// RVA: 0x22D0B04 Offset: 0x22D0B04 VA: 0x22D0B04
	public byte[] SignData(byte[] buffer) { }

	// RVA: 0x22D0CA0 Offset: 0x22D0CA0 VA: 0x22D0CA0
	public byte[] SignData(byte[] buffer, int offset, int count) { }

	// RVA: 0x22D0F28 Offset: 0x22D0F28 VA: 0x22D0F28
	public byte[] SignData(Stream inputStream) { }

	// RVA: 0x22D10FC Offset: 0x22D10FC VA: 0x22D10FC
	public byte[] SignHash(byte[] rgbHash, string str) { }

	// RVA: 0x22D1200 Offset: 0x22D1200 VA: 0x22D1200
	public bool VerifyData(byte[] rgbData, byte[] rgbSignature) { }

	// RVA: 0x22D1264 Offset: 0x22D1264 VA: 0x22D1264
	public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature) { }

	// RVA: 0x22D1384 Offset: 0x22D1384 VA: 0x22D1384 Slot: 14
	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }

	// RVA: 0x22D13A8 Offset: 0x22D13A8 VA: 0x22D13A8 Slot: 15
	protected override byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22D15D8 Offset: 0x22D15D8 VA: 0x22D15D8 Slot: 16
	protected override byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x22D1700 Offset: 0x22D1700 VA: 0x22D1700 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x22D1760 Offset: 0x22D1760 VA: 0x22D1760
	private void OnKeyGenerated(object sender, EventArgs e) { }

	// RVA: 0x22D17E8 Offset: 0x22D17E8 VA: 0x22D17E8 Slot: 25
	public CspKeyContainerInfo get_CspKeyContainerInfo() { }

	[ComVisibleAttribute] // RVA: 0xD9A944 Offset: 0xD9A944 VA: 0xD9A944
	// RVA: 0x22D17F0 Offset: 0x22D17F0 VA: 0x22D17F0 Slot: 23
	public byte[] ExportCspBlob(bool includePrivateParameters) { }

	[ComVisibleAttribute] // RVA: 0xD9A958 Offset: 0xD9A958 VA: 0xD9A958
	// RVA: 0x22D1804 Offset: 0x22D1804 VA: 0x22D1804 Slot: 24
	public void ImportCspBlob(byte[] keyBlob) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD916F0 Offset: 0xD916F0 VA: 0xD916F0
