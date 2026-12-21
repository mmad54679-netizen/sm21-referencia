// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 210101-210119

internal static class SystemCertificateValidator // TypeDefIndex: 2547
{
	// Fields
	private static bool is_macosx; // 0x0
	private static X509KeyUsageFlags s_flags; // 0x4

	// Methods

	// RVA: 0x1CFCCD8 Offset: 0x1CFCCD8 VA: 0x1CFCCD8
	private static void .cctor() { }

	// RVA: 0x1CFCD74 Offset: 0x1CFCD74 VA: 0x1CFCD74
	public static X509Chain CreateX509Chain(X509CertificateCollection certs) { }

	// RVA: 0x1CF8300 Offset: 0x1CF8300 VA: 0x1CF8300
	internal static bool NeedsChain(MonoTlsSettings settings) { }
}

// Namespace: Mono.Net.Security.Private
