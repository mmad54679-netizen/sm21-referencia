// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217224-217329

internal class X509Certificate2ImplMono : X509Certificate2Impl // TypeDefIndex: 2776
{
	// Fields
	private bool _archived; // 0x18
	private X509ExtensionCollection _extensions; // 0x20
	private PublicKey _publicKey; // 0x28
	private X500DistinguishedName issuer_name; // 0x30
	private X500DistinguishedName subject_name; // 0x38
	private Oid signature_algorithm; // 0x40
	private X509CertificateImplCollection intermediateCerts; // 0x48
	private X509Certificate _cert; // 0x50
	private static string empty_error; // 0x0
	private static byte[] commonName; // 0x8
	private static byte[] email; // 0x10
	private static byte[] signedData; // 0x18

	// Properties
	public override bool IsValid { get; }
	public override AsymmetricAlgorithm PrivateKey { get; }
	public override PublicKey PublicKey { get; }
	public override Oid SignatureAlgorithm { get; }
	public override int Version { get; }
	internal override X509CertificateImplCollection IntermediateCertificates { get; }

	// Methods

	// RVA: 0x1AA6B60 Offset: 0x1AA6B60 VA: 0x1AA6B60 Slot: 5
	public override bool get_IsValid() { }

	// RVA: 0x1AA6B70 Offset: 0x1AA6B70 VA: 0x1AA6B70
	private void .ctor(X509Certificate cert) { }

	// RVA: 0x1AA6B9C Offset: 0x1AA6B9C VA: 0x1AA6B9C
	private void .ctor(X509Certificate2ImplMono other) { }

	// RVA: 0x1AA6BE8 Offset: 0x1AA6BE8 VA: 0x1AA6BE8 Slot: 6
	public override X509CertificateImpl Clone() { }

	// RVA: 0x1AA6C54 Offset: 0x1AA6C54 VA: 0x1AA6C54 Slot: 7
	public override string GetIssuerName(bool legacyV1Mode) { }

	// RVA: 0x1AA6D18 Offset: 0x1AA6D18 VA: 0x1AA6D18 Slot: 8
	public override string GetSubjectName(bool legacyV1Mode) { }

	// RVA: 0x1AA6DE0 Offset: 0x1AA6DE0 VA: 0x1AA6DE0 Slot: 9
	public override byte[] GetRawCertData() { }

	// RVA: 0x1AA6E18 Offset: 0x1AA6E18 VA: 0x1AA6E18 Slot: 12
	protected override byte[] GetCertHash(bool lazy) { }

	// RVA: 0x1AA6E74 Offset: 0x1AA6E74 VA: 0x1AA6E74 Slot: 10
	public override DateTime GetValidFrom() { }

	// RVA: 0x1AA6EB0 Offset: 0x1AA6EB0 VA: 0x1AA6EB0 Slot: 11
	public override DateTime GetValidUntil() { }

	// RVA: 0x1AA6EEC Offset: 0x1AA6EEC VA: 0x1AA6EEC Slot: 13
	public override bool Equals(X509CertificateImpl other, out bool result) { }

	// RVA: 0x1AA6EF8 Offset: 0x1AA6EF8 VA: 0x1AA6EF8 Slot: 14
	public override byte[] GetSerialNumber() { }

	// RVA: 0x1AA6F30 Offset: 0x1AA6F30 VA: 0x1AA6F30
	public void .ctor() { }

	// RVA: 0x1AA6F58 Offset: 0x1AA6F58 VA: 0x1AA6F58 Slot: 17
	public override AsymmetricAlgorithm get_PrivateKey() { }

	// RVA: 0x1AA728C Offset: 0x1AA728C VA: 0x1AA728C Slot: 18
	public override PublicKey get_PublicKey() { }

	// RVA: 0x1AA7428 Offset: 0x1AA7428 VA: 0x1AA7428 Slot: 19
	public override Oid get_SignatureAlgorithm() { }

	// RVA: 0x1AA7540 Offset: 0x1AA7540 VA: 0x1AA7540 Slot: 20
	public override int get_Version() { }

	// RVA: 0x1AA75EC Offset: 0x1AA75EC VA: 0x1AA75EC
	private X509Certificate ImportPkcs12(byte[] rawData, string password) { }

	[MonoTODOAttribute] // RVA: 0xDA4A7C Offset: 0xDA4A7C VA: 0xDA4A7C
	// RVA: 0x1AA7CB0 Offset: 0x1AA7CB0 VA: 0x1AA7CB0 Slot: 22
	public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags) { }

	// RVA: 0x1AA7F28 Offset: 0x1AA7F28 VA: 0x1AA7F28 Slot: 23
	public override void Reset() { }

	// RVA: 0x1AA7F6C Offset: 0x1AA7F6C VA: 0x1AA7F6C Slot: 3
	public override string ToString() { }

	// RVA: 0x1AA7FE0 Offset: 0x1AA7FE0 VA: 0x1AA7FE0 Slot: 15
	public override string ToString(bool verbose) { }

	// RVA: 0x1AA85EC Offset: 0x1AA85EC VA: 0x1AA85EC
	private static void AppendBuffer(StringBuilder sb, byte[] buffer) { }

	// RVA: 0x1AA86E4 Offset: 0x1AA86E4 VA: 0x1AA86E4 Slot: 21
	internal override X509CertificateImplCollection get_IntermediateCertificates() { }

	// RVA: 0x1AA86EC Offset: 0x1AA86EC VA: 0x1AA86EC
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
[DefaultMemberAttribute] // RVA: 0xDA390C Offset: 0xDA390C VA: 0xDA390C
[Serializable]
