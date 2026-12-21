// namespace: (global)
// kind: class
// source: dump.cs lines 170576-170603

public class PKCS7.EncryptedData // TypeDefIndex: 1624
{
	// Fields
	private byte _version; // 0x10
	private PKCS7.ContentInfo _content; // 0x18
	private PKCS7.ContentInfo _encryptionAlgorithm; // 0x20
	private byte[] _encrypted; // 0x28

	// Properties
	public PKCS7.ContentInfo EncryptionAlgorithm { get; }
	public byte[] EncryptedContent { get; }

	// Methods

	// RVA: 0x25708E4 Offset: 0x25708E4 VA: 0x25708E4
	public void .ctor() { }

	// RVA: 0x257090C Offset: 0x257090C VA: 0x257090C
	public void .ctor(ASN1 asn1) { }

	// RVA: 0x2570BC0 Offset: 0x2570BC0 VA: 0x2570BC0
	public PKCS7.ContentInfo get_EncryptionAlgorithm() { }

	// RVA: 0x2570BC8 Offset: 0x2570BC8 VA: 0x2570BC8
	public byte[] get_EncryptedContent() { }
}

// Namespace: Mono.Security.X509
