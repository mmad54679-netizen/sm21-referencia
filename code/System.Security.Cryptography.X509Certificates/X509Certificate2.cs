// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217101-217174

public class X509Certificate2 : X509Certificate // TypeDefIndex: 2773
{
	// Fields
	private string friendlyName; // 0x30
	private static byte[] signedData; // 0x0

	// Properties
	internal X509Certificate2Impl Impl { get; }
	public DateTime NotAfter { get; }
	public DateTime NotBefore { get; }
	public AsymmetricAlgorithm PrivateKey { get; }
	public PublicKey PublicKey { get; }
	public string SerialNumber { get; }
	public Oid SignatureAlgorithm { get; }
	public string Thumbprint { get; }
	public int Version { get; }

	// Methods

	// RVA: 0x1AA6100 Offset: 0x1AA6100 VA: 0x1AA6100
	internal X509Certificate2Impl get_Impl() { }

	// RVA: 0x1AA619C Offset: 0x1AA619C VA: 0x1AA619C
	public void .ctor() { }

	// RVA: 0x1AA61FC Offset: 0x1AA61FC VA: 0x1AA61FC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1AA6284 Offset: 0x1AA6284 VA: 0x1AA6284
	public DateTime get_NotAfter() { }

	// RVA: 0x1AA62C8 Offset: 0x1AA62C8 VA: 0x1AA62C8
	public DateTime get_NotBefore() { }

	// RVA: 0x1AA630C Offset: 0x1AA630C VA: 0x1AA630C
	public AsymmetricAlgorithm get_PrivateKey() { }

	// RVA: 0x1AA6334 Offset: 0x1AA6334 VA: 0x1AA6334
	public PublicKey get_PublicKey() { }

	// RVA: 0x1AA635C Offset: 0x1AA635C VA: 0x1AA635C
	public string get_SerialNumber() { }

	// RVA: 0x1AA6368 Offset: 0x1AA6368 VA: 0x1AA6368
	public Oid get_SignatureAlgorithm() { }

	// RVA: 0x1AA6390 Offset: 0x1AA6390 VA: 0x1AA6390
	public string get_Thumbprint() { }

	// RVA: 0x1AA639C Offset: 0x1AA639C VA: 0x1AA639C
	public int get_Version() { }

	[MonoTODOAttribute] // RVA: 0xDA4A44 Offset: 0xDA4A44 VA: 0xDA4A44
	// RVA: 0x1AA63C4 Offset: 0x1AA63C4 VA: 0x1AA63C4 Slot: 14
	public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags) { }

	// RVA: 0x1AA6404 Offset: 0x1AA6404 VA: 0x1AA6404 Slot: 16
	public override void Reset() { }

	// RVA: 0x1AA6464 Offset: 0x1AA6464 VA: 0x1AA6464 Slot: 3
	public override string ToString() { }

	// RVA: 0x1AA64D8 Offset: 0x1AA64D8 VA: 0x1AA64D8 Slot: 13
	public override string ToString(bool verbose) { }

	// RVA: 0x1AA692C Offset: 0x1AA692C VA: 0x1AA692C
	private static void AppendBuffer(StringBuilder sb, byte[] buffer) { }

	// RVA: 0x1AA6A24 Offset: 0x1AA6A24 VA: 0x1AA6A24
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
[DefaultMemberAttribute] // RVA: 0xDA38D4 Offset: 0xDA38D4 VA: 0xDA38D4
