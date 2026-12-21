// namespace: Mono.Security.X509
// kind: class
// source: dump.cs lines 1491-1607

internal class PKCS12 : ICloneable // TypeDefIndex: 51
{
	// Fields
	private byte[] _password; // 0x10
	private ArrayList _keyBags; // 0x18
	private ArrayList _secretBags; // 0x20
	private X509CertificateCollection _certs; // 0x28
	private bool _keyBagsChanged; // 0x30
	private bool _secretBagsChanged; // 0x31
	private bool _certsChanged; // 0x32
	private int _iterations; // 0x34
	private ArrayList _safeBags; // 0x38
	private RandomNumberGenerator _rng; // 0x40
	private static int password_max_length; // 0x0

	// Properties
	public string Password { set; }
	public int IterationCount { get; set; }
	public ArrayList Keys { get; }
	public X509CertificateCollection Certificates { get; }
	internal RandomNumberGenerator RNG { get; }
	public static int MaximumPasswordLength { get; }

	// Methods

	// RVA: 0x21E3CB8 Offset: 0x21E3CB8 VA: 0x21E3CB8
	public void .ctor() { }

	// RVA: 0x21E3D8C Offset: 0x21E3D8C VA: 0x21E3D8C
	public void .ctor(byte[] data) { }

	// RVA: 0x21E4614 Offset: 0x21E4614 VA: 0x21E4614
	public void .ctor(byte[] data, string password) { }

	// RVA: 0x21E3FA4 Offset: 0x21E3FA4 VA: 0x21E3FA4
	private void Decode(byte[] data) { }

	// RVA: 0x21E4F1C Offset: 0x21E4F1C VA: 0x21E4F1C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x21E3DC4 Offset: 0x21E3DC4 VA: 0x21E3DC4
	public void set_Password(string value) { }

	// RVA: 0x21E4F9C Offset: 0x21E4F9C VA: 0x21E4F9C
	public int get_IterationCount() { }

	// RVA: 0x21E4FA4 Offset: 0x21E4FA4 VA: 0x21E4FA4
	public void set_IterationCount(int value) { }

	// RVA: 0x21E4FAC Offset: 0x21E4FAC VA: 0x21E4FAC
	public ArrayList get_Keys() { }

	// RVA: 0x21E578C Offset: 0x21E578C VA: 0x21E578C
	public X509CertificateCollection get_Certificates() { }

	// RVA: 0x21E5CB8 Offset: 0x21E5CB8 VA: 0x21E5CB8
	internal RandomNumberGenerator get_RNG() { }

	// RVA: 0x21E479C Offset: 0x21E479C VA: 0x21E479C
	private bool Compare(byte[] expected, byte[] actual) { }

	// RVA: 0x21E5CE4 Offset: 0x21E5CE4 VA: 0x21E5CE4
	private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount) { }

	// RVA: 0x21E5604 Offset: 0x21E5604 VA: 0x21E5604
	public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData) { }

	// RVA: 0x21E4E74 Offset: 0x21E4E74 VA: 0x21E4E74
	public byte[] Decrypt(PKCS7.EncryptedData ed) { }

	// RVA: 0x21E6510 Offset: 0x21E6510 VA: 0x21E6510
	public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data) { }

	// RVA: 0x21E66EC Offset: 0x21E66EC VA: 0x21E66EC
	private DSAParameters GetExistingParameters(out bool found) { }

	// RVA: 0x21E6BCC Offset: 0x21E6BCC VA: 0x21E6BCC
	private void AddPrivateKey(PKCS8.PrivateKeyInfo pki) { }

	// RVA: 0x21E4818 Offset: 0x21E4818 VA: 0x21E4818
	private void ReadSafeBag(ASN1 safeBag) { }

	// RVA: 0x21E6D78 Offset: 0x21E6D78 VA: 0x21E6D78
	private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes) { }

	// RVA: 0x21E4658 Offset: 0x21E4658 VA: 0x21E4658
	private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data) { }

	// RVA: 0x21E78FC Offset: 0x21E78FC VA: 0x21E78FC
	public byte[] GetBytes() { }

	// RVA: 0x21E9770 Offset: 0x21E9770 VA: 0x21E9770
	private PKCS7.ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid) { }

	// RVA: 0x21E9768 Offset: 0x21E9768 VA: 0x21E9768
	public void AddCertificate(X509Certificate cert) { }

	// RVA: 0x21E9A44 Offset: 0x21E9A44 VA: 0x21E9A44
	public void AddCertificate(X509Certificate cert, IDictionary attributes) { }

	// RVA: 0x21E9760 Offset: 0x21E9760 VA: 0x21E9760
	public void RemoveCertificate(X509Certificate cert) { }

	// RVA: 0x21E9C84 Offset: 0x21E9C84 VA: 0x21E9C84
	public void RemoveCertificate(X509Certificate cert, IDictionary attrs) { }

	// RVA: 0x21EA160 Offset: 0x21EA160 VA: 0x21EA160 Slot: 4
	public object Clone() { }

	// RVA: 0x21EA238 Offset: 0x21EA238 VA: 0x21EA238
	public static int get_MaximumPasswordLength() { }

	// RVA: 0x21EA2A0 Offset: 0x21EA2A0 VA: 0x21EA2A0
	private static void .cctor() { }
}

// Namespace: 
