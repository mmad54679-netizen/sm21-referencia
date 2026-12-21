// namespace: System.Net.Security
// kind: class
// source: dump.cs lines 224808-224825

internal sealed class LocalCertSelectionCallback : MulticastDelegate // TypeDefIndex: 2974
{
	// Methods

	// RVA: 0x1DE5CFC Offset: 0x1DE5CFC VA: 0x1DE5CFC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DE5D0C Offset: 0x1DE5D0C VA: 0x1DE5D0C Slot: 12
	public virtual X509Certificate Invoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers) { }

	// RVA: 0x1DE614C Offset: 0x1DE614C VA: 0x1DE614C Slot: 13
	public virtual IAsyncResult BeginInvoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers, AsyncCallback callback, object object) { }

	// RVA: 0x1DE6180 Offset: 0x1DE6180 VA: 0x1DE6180 Slot: 14
	public virtual X509Certificate EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Net.Security
