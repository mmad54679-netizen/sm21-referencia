// namespace: Mono.Security.X509
// kind: class
// source: dump.cs lines 170627-170743

public class PKCS12 : ICloneable // TypeDefIndex: 1626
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

	// RVA: 0x2574B0C Offset: 0x2574B0C VA: 0x2574B0C
	public void .ctor() { }

	// RVA: 0x2574BE0 Offset: 0x2574BE0 VA: 0x2574BE0
	public void .ctor(byte[] data) { }

	// RVA: 0x2575404 Offset: 0x2575404 VA: 0x2575404
	public void .ctor(byte[] data, string password) { }

	// RVA: 0x2574DF8 Offset: 0x2574DF8 VA: 0x2574DF8
	private void Decode(byte[] data) { }

	// RVA: 0x2575CE0 Offset: 0x2575CE0 VA: 0x2575CE0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2574C18 Offset: 0x2574C18 VA: 0x2574C18
	public void set_Password(string value) { }

	// RVA: 0x2575D60 Offset: 0x2575D60 VA: 0x2575D60
	public int get_IterationCount() { }

	// RVA: 0x2575D68 Offset: 0x2575D68 VA: 0x2575D68
	public void set_IterationCount(int value) { }

	// RVA: 0x2575D70 Offset: 0x2575D70 VA: 0x2575D70
	public ArrayList get_Keys() { }

	// RVA: 0x2576540 Offset: 0x2576540 VA: 0x2576540
	public X509CertificateCollection get_Certificates() { }

	// RVA: 0x25768C4 Offset: 0x25768C4 VA: 0x25768C4
	internal RandomNumberGenerator get_RNG() { }

	// RVA: 0x257558C Offset: 0x257558C VA: 0x257558C
	private bool Compare(byte[] expected, byte[] actual) { }

	// RVA: 0x25768F0 Offset: 0x25768F0 VA: 0x25768F0
	private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount) { }

	// RVA: 0x25763B8 Offset: 0x25763B8 VA: 0x25763B8
	public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData) { }

	// RVA: 0x2575C44 Offset: 0x2575C44 VA: 0x2575C44
	public byte[] Decrypt(PKCS7.EncryptedData ed) { }

	// RVA: 0x2576FD4 Offset: 0x2576FD4 VA: 0x2576FD4
	public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data) { }

	// RVA: 0x25771B0 Offset: 0x25771B0 VA: 0x25771B0
	private DSAParameters GetExistingParameters(out bool found) { }

	// RVA: 0x25773E8 Offset: 0x25773E8 VA: 0x25773E8
	private void AddPrivateKey(PKCS8.PrivateKeyInfo pki) { }

	// RVA: 0x2575608 Offset: 0x2575608 VA: 0x2575608
	private void ReadSafeBag(ASN1 safeBag) { }

	// RVA: 0x2577594 Offset: 0x2577594 VA: 0x2577594
	private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes) { }

	// RVA: 0x2575448 Offset: 0x2575448 VA: 0x2575448
	private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data) { }

	// RVA: 0x257813C Offset: 0x257813C VA: 0x257813C
	public byte[] GetBytes() { }

	// RVA: 0x2579FE8 Offset: 0x2579FE8 VA: 0x2579FE8
	private PKCS7.ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid) { }

	// RVA: 0x2579FE0 Offset: 0x2579FE0 VA: 0x2579FE0
	public void AddCertificate(X509Certificate cert) { }

	// RVA: 0x257A2C8 Offset: 0x257A2C8 VA: 0x257A2C8
	public void AddCertificate(X509Certificate cert, IDictionary attributes) { }

	// RVA: 0x2579FD8 Offset: 0x2579FD8 VA: 0x2579FD8
	public void RemoveCertificate(X509Certificate cert) { }

	// RVA: 0x257A4FC Offset: 0x257A4FC VA: 0x257A4FC
	public void RemoveCertificate(X509Certificate cert, IDictionary attrs) { }

	// RVA: 0x257A9CC Offset: 0x257A9CC VA: 0x257A9CC Slot: 4
	public object Clone() { }

	// RVA: 0x257AAA4 Offset: 0x257AAA4 VA: 0x257AAA4
	public static int get_MaximumPasswordLength() { }

	// RVA: 0x257AB0C Offset: 0x257AB0C VA: 0x257AB0C
	private static void .cctor() { }
}

// Namespace: 
