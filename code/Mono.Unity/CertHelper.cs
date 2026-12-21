// namespace: Mono.Unity
// kind: class
// source: dump.cs lines 207671-207685

internal static class CertHelper // TypeDefIndex: 2447
{
	// Methods

	// RVA: 0x1CFCE58 Offset: 0x1CFCE58 VA: 0x1CFCE58
	public static void AddCertificatesToNativeChain(UnityTls.unitytls_x509list* nativeCertificateChain, X509CertificateCollection certificates, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFCFB0 Offset: 0x1CFCFB0 VA: 0x1CFCFB0
	public static void AddCertificateToNativeChain(UnityTls.unitytls_x509list* nativeCertificateChain, X509Certificate certificate, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFD4D4 Offset: 0x1CFD4D4 VA: 0x1CFD4D4
	public static X509CertificateCollection NativeChainToManagedCollection(UnityTls.unitytls_x509list_ref nativeCertificateChain, UnityTls.unitytls_errorstate* errorState) { }
}

// Namespace: Mono.Unity
