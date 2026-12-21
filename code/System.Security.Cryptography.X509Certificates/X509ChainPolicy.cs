// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217575-217600

public sealed class X509ChainPolicy // TypeDefIndex: 2785
{
	// Fields
	private OidCollection apps; // 0x10
	private OidCollection cert; // 0x18
	private X509CertificateCollection store; // 0x20
	private X509Certificate2Collection store2; // 0x28
	private X509RevocationFlag rflag; // 0x30
	private X509RevocationMode mode; // 0x34
	private TimeSpan timeout; // 0x38
	private X509VerificationFlags vflags; // 0x40
	private DateTime vtime; // 0x48

	// Methods

	// RVA: 0x1FBC1B4 Offset: 0x1FBC1B4 VA: 0x1FBC1B4
	public void .ctor() { }

	// RVA: 0x1FBC340 Offset: 0x1FBC340 VA: 0x1FBC340
	internal void .ctor(X509CertificateCollection store) { }

	// RVA: 0x1FBC250 Offset: 0x1FBC250 VA: 0x1FBC250
	public void Reset() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
