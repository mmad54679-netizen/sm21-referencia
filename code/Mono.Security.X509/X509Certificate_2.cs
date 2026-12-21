// namespace: Mono.Security.X509
// kind: class
// source: dump.cs lines 170833-170948

public class X509Certificate : ISerializable // TypeDefIndex: 1629
{
	// Fields
	private ASN1 decoder; // 0x10
	private byte[] m_encodedcert; // 0x18
	private DateTime m_from; // 0x20
	private DateTime m_until; // 0x28
	private ASN1 issuer; // 0x30
	private string m_issuername; // 0x38
	private string m_keyalgo; // 0x40
	private byte[] m_keyalgoparams; // 0x48
	private ASN1 subject; // 0x50
	private string m_subject; // 0x58
	private byte[] m_publickey; // 0x60
	private byte[] signature; // 0x68
	private string m_signaturealgo; // 0x70
	private byte[] m_signaturealgoparams; // 0x78
	private RSA _rsa; // 0x80
	private DSA _dsa; // 0x88
	private int version; // 0x90
	private byte[] serialnumber; // 0x98
	private byte[] issuerUniqueID; // 0xA0
	private byte[] subjectUniqueID; // 0xA8
	private X509ExtensionCollection extensions; // 0xB0
	private static string encoding_error; // 0x0

	// Properties
	public DSA DSA { get; set; }
	public virtual string IssuerName { get; }
	public virtual string KeyAlgorithm { get; }
	public virtual byte[] KeyAlgorithmParameters { get; }
	public virtual byte[] PublicKey { get; }
	public virtual RSA RSA { get; set; }
	public virtual byte[] RawData { get; }
	public virtual byte[] SerialNumber { get; }
	public virtual string SignatureAlgorithm { get; }
	public virtual string SubjectName { get; }
	public virtual DateTime ValidFrom { get; }
	public virtual DateTime ValidUntil { get; }
	public int Version { get; }

	// Methods

	// RVA: 0x2BB284C Offset: 0x2BB284C VA: 0x2BB284C
	private void Parse(byte[] data) { }

	// RVA: 0x2BB328C Offset: 0x2BB328C VA: 0x2BB328C
	public void .ctor(byte[] data) { }

	// RVA: 0x2BB3554 Offset: 0x2BB3554 VA: 0x2BB3554
	private byte[] GetUnsignedBigInteger(byte[] integer) { }

	// RVA: 0x2BB3600 Offset: 0x2BB3600 VA: 0x2BB3600
	public DSA get_DSA() { }

	// RVA: 0x2BB38AC Offset: 0x2BB38AC VA: 0x2BB38AC
	public void set_DSA(DSA value) { }

	// RVA: 0x2BB38BC Offset: 0x2BB38BC VA: 0x2BB38BC Slot: 5
	public virtual string get_IssuerName() { }

	// RVA: 0x2BB38C4 Offset: 0x2BB38C4 VA: 0x2BB38C4 Slot: 6
	public virtual string get_KeyAlgorithm() { }

	// RVA: 0x2BB38CC Offset: 0x2BB38CC VA: 0x2BB38CC Slot: 7
	public virtual byte[] get_KeyAlgorithmParameters() { }

	// RVA: 0x2BB3948 Offset: 0x2BB3948 VA: 0x2BB3948 Slot: 8
	public virtual byte[] get_PublicKey() { }

	// RVA: 0x2BB39C4 Offset: 0x2BB39C4 VA: 0x2BB39C4 Slot: 9
	public virtual RSA get_RSA() { }

	// RVA: 0x2BB3B70 Offset: 0x2BB3B70 VA: 0x2BB3B70 Slot: 10
	public virtual void set_RSA(RSA value) { }

	// RVA: 0x2BB3B80 Offset: 0x2BB3B80 VA: 0x2BB3B80 Slot: 11
	public virtual byte[] get_RawData() { }

	// RVA: 0x2BB3BFC Offset: 0x2BB3BFC VA: 0x2BB3BFC Slot: 12
	public virtual byte[] get_SerialNumber() { }

	// RVA: 0x2BB3C78 Offset: 0x2BB3C78 VA: 0x2BB3C78 Slot: 13
	public virtual string get_SignatureAlgorithm() { }

	// RVA: 0x2BB3C80 Offset: 0x2BB3C80 VA: 0x2BB3C80 Slot: 14
	public virtual string get_SubjectName() { }

	// RVA: 0x2BB3C88 Offset: 0x2BB3C88 VA: 0x2BB3C88 Slot: 15
	public virtual DateTime get_ValidFrom() { }

	// RVA: 0x2BB3C90 Offset: 0x2BB3C90 VA: 0x2BB3C90 Slot: 16
	public virtual DateTime get_ValidUntil() { }

	// RVA: 0x2BB3C98 Offset: 0x2BB3C98 VA: 0x2BB3C98
	public int get_Version() { }

	// RVA: 0x2BB3CA0 Offset: 0x2BB3CA0 VA: 0x2BB3CA0
	public ASN1 GetIssuerName() { }

	// RVA: 0x2BB3CA8 Offset: 0x2BB3CA8 VA: 0x2BB3CA8
	public ASN1 GetSubjectName() { }

	// RVA: 0x2BB3CB0 Offset: 0x2BB3CB0 VA: 0x2BB3CB0 Slot: 17
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2BB3428 Offset: 0x2BB3428 VA: 0x2BB3428
	private static byte[] PEM(string type, byte[] data) { }

	// RVA: 0x2BB3D1C Offset: 0x2BB3D1C VA: 0x2BB3D1C
	private static void .cctor() { }
}

// Namespace: Mono.Security.X509
[DefaultMemberAttribute] // RVA: 0xD9D0B0 Offset: 0xD9D0B0 VA: 0xD9D0B0
[Serializable]
