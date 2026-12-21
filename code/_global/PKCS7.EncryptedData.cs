// namespace: (global)
// kind: class
// source: dump.cs lines 1440-1467

public class PKCS7.EncryptedData // TypeDefIndex: 49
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

	// RVA: 0x21E393C Offset: 0x21E393C VA: 0x21E393C
	public void .ctor() { }

	// RVA: 0x21E3964 Offset: 0x21E3964 VA: 0x21E3964
	public void .ctor(ASN1 asn1) { }

	// RVA: 0x21E3C34 Offset: 0x21E3C34 VA: 0x21E3C34
	public PKCS7.ContentInfo get_EncryptionAlgorithm() { }

	// RVA: 0x21E3C3C Offset: 0x21E3C3C VA: 0x21E3C3C
	public byte[] get_EncryptedContent() { }
}

// Namespace: Mono.Security.X509
