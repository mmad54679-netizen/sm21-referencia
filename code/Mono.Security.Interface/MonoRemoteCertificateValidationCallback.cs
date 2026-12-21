// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 171897-171914

public sealed class MonoRemoteCertificateValidationCallback : MulticastDelegate // TypeDefIndex: 1654
{
	// Methods

	// RVA: 0x256FA40 Offset: 0x256FA40 VA: 0x256FA40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x256FA50 Offset: 0x256FA50 VA: 0x256FA50 Slot: 12
	public virtual bool Invoke(string targetHost, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors) { }

	// RVA: 0x256FE94 Offset: 0x256FE94 VA: 0x256FE94 Slot: 13
	public virtual IAsyncResult BeginInvoke(string targetHost, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors, AsyncCallback callback, object object) { }

	// RVA: 0x256FF44 Offset: 0x256FF44 VA: 0x256FF44 Slot: 14
	public virtual bool EndInvoke(IAsyncResult result) { }
}

// Namespace: Mono.Security.Interface
