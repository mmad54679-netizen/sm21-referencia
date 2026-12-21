// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 86913-86961

internal static class X509Helper // TypeDefIndex: 1061
{
	// Fields
	private static INativeCertificateHelper nativeHelper; // 0x0

	// Methods

	// RVA: 0x207408C Offset: 0x207408C VA: 0x207408C
	internal static void InstallNativeHelper(INativeCertificateHelper helper) { }

	// RVA: 0x20740F8 Offset: 0x20740F8 VA: 0x20740F8
	private static X509CertificateImpl Import(byte[] rawData) { }

	// RVA: 0x2072C50 Offset: 0x2072C50 VA: 0x2072C50
	public static X509CertificateImpl InitFromCertificate(X509Certificate cert) { }

	// RVA: 0x2072AD4 Offset: 0x2072AD4 VA: 0x2072AD4
	public static X509CertificateImpl InitFromCertificate(X509CertificateImpl impl) { }

	// RVA: 0x2072E14 Offset: 0x2072E14 VA: 0x2072E14
	public static bool IsValid(X509CertificateImpl impl) { }

	// RVA: 0x2072D90 Offset: 0x2072D90 VA: 0x2072D90
	internal static void ThrowIfContextInvalid(X509CertificateImpl impl) { }

	// RVA: 0x2073830 Offset: 0x2073830 VA: 0x2073830
	internal static Exception GetInvalidContextException() { }

	// RVA: 0x20742C8 Offset: 0x20742C8 VA: 0x20742C8
	internal static X509Certificate ImportPkcs12(byte[] rawData, string password) { }

	// RVA: 0x207468C Offset: 0x207468C VA: 0x207468C
	private static byte[] PEM(string type, byte[] data) { }

	// RVA: 0x20749E0 Offset: 0x20749E0 VA: 0x20749E0
	private static byte[] ConvertData(byte[] data) { }

	// RVA: 0x20740FC Offset: 0x20740FC VA: 0x20740FC
	private static X509CertificateImpl ImportCore(byte[] rawData) { }

	// RVA: 0x20734F0 Offset: 0x20734F0 VA: 0x20734F0
	public static X509CertificateImpl Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags) { }

	// RVA: 0x2072FAC Offset: 0x2072FAC VA: 0x2072FAC
	public static string ToHexString(byte[] data) { }
}

// Namespace: System.Runtime.Versioning
[AttributeUsageAttribute] // RVA: 0xD917C8 Offset: 0xD917C8 VA: 0xD917C8
