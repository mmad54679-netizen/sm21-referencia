// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 171915-171932

public sealed class MonoLocalCertificateSelectionCallback : MulticastDelegate // TypeDefIndex: 1655
{
	// Methods

	// RVA: 0x256F5B0 Offset: 0x256F5B0 VA: 0x256F5B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x256F5C0 Offset: 0x256F5C0 VA: 0x256F5C0 Slot: 12
	public virtual X509Certificate Invoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers) { }

	// RVA: 0x256FA00 Offset: 0x256FA00 VA: 0x256FA00 Slot: 13
	public virtual IAsyncResult BeginInvoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers, AsyncCallback callback, object object) { }

	// RVA: 0x256FA34 Offset: 0x256FA34 VA: 0x256FA34 Slot: 14
	public virtual X509Certificate EndInvoke(IAsyncResult result) { }
}

// Namespace: Mono.Security.Interface
