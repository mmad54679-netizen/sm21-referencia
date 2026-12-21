// namespace: Mono.Security.X509
// kind: class
// source: dump.cs lines 1697-1790

internal class X509Certificate : ISerializable // TypeDefIndex: 54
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
	public DSA DSA { get; }
	public virtual string IssuerName { get; }
	public virtual byte[] KeyAlgorithmParameters { get; }
	public virtual RSA RSA { get; }
	public virtual byte[] RawData { get; }
	public virtual byte[] SerialNumber { get; }
	public virtual string SubjectName { get; }
	public virtual DateTime ValidFrom { get; }
	public virtual DateTime ValidUntil { get; }

	// Methods

	// RVA: 0x21EB668 Offset: 0x21EB668 VA: 0x21EB668
	private void Parse(byte[] data) { }

	// RVA: 0x21E5B1C Offset: 0x21E5B1C VA: 0x21E5B1C
	public void .ctor(byte[] data) { }

	// RVA: 0x21EC084 Offset: 0x21EC084 VA: 0x21EC084
	private byte[] GetUnsignedBigInteger(byte[] integer) { }

	// RVA: 0x21E6920 Offset: 0x21E6920 VA: 0x21E6920
	public DSA get_DSA() { }

	// RVA: 0x21EC130 Offset: 0x21EC130 VA: 0x21EC130 Slot: 5
	public virtual string get_IssuerName() { }

	// RVA: 0x21EC138 Offset: 0x21EC138 VA: 0x21EC138 Slot: 6
	public virtual byte[] get_KeyAlgorithmParameters() { }

	// RVA: 0x21EC1B4 Offset: 0x21EC1B4 VA: 0x21EC1B4 Slot: 7
	public virtual RSA get_RSA() { }

	// RVA: 0x21EC360 Offset: 0x21EC360 VA: 0x21EC360 Slot: 8
	public virtual byte[] get_RawData() { }

	// RVA: 0x21EC3DC Offset: 0x21EC3DC VA: 0x21EC3DC Slot: 9
	public virtual byte[] get_SerialNumber() { }

	// RVA: 0x21EC458 Offset: 0x21EC458 VA: 0x21EC458 Slot: 10
	public virtual string get_SubjectName() { }

	// RVA: 0x21EC460 Offset: 0x21EC460 VA: 0x21EC460 Slot: 11
	public virtual DateTime get_ValidFrom() { }

	// RVA: 0x21EC468 Offset: 0x21EC468 VA: 0x21EC468 Slot: 12
	public virtual DateTime get_ValidUntil() { }

	// RVA: 0x21EC470 Offset: 0x21EC470 VA: 0x21EC470
	public ASN1 GetIssuerName() { }

	// RVA: 0x21EC478 Offset: 0x21EC478 VA: 0x21EC478
	public ASN1 GetSubjectName() { }

	// RVA: 0x21EC480 Offset: 0x21EC480 VA: 0x21EC480 Slot: 13
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x21EBF58 Offset: 0x21EBF58 VA: 0x21EBF58
	private static byte[] PEM(string type, byte[] data) { }

	// RVA: 0x21EC4EC Offset: 0x21EC4EC VA: 0x21EC4EC
	private static void .cctor() { }
}

// Namespace: Mono.Security.X509
[DefaultMemberAttribute] // RVA: 0xD8D0EC Offset: 0xD8D0EC VA: 0xD8D0EC
[Serializable]
