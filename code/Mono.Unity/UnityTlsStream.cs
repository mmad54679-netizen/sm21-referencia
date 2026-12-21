// namespace: Mono.Unity
// kind: class
// source: dump.cs lines 208737-208748

internal class UnityTlsStream : MobileAuthenticatedStream // TypeDefIndex: 2504
{
	// Methods

	// RVA: 0x2261184 Offset: 0x2261184 VA: 0x2261184
	public void .ctor(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MonoTlsProvider provider) { }

	// RVA: 0x22617B4 Offset: 0x22617B4 VA: 0x22617B4 Slot: 51
	protected override MobileTlsContext CreateContext(bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert) { }
}

// Namespace: Mono.Net
