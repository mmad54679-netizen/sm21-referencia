// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209547-209564

internal sealed class ServerCertValidationCallbackWrapper : MulticastDelegate // TypeDefIndex: 2534
{
	// Methods

	// RVA: 0x1CFCBEC Offset: 0x1CFCBEC VA: 0x1CFCBEC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CF7EBC Offset: 0x1CF7EBC VA: 0x1CF7EBC Slot: 12
	public virtual bool Invoke(ServerCertValidationCallback callback, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors) { }

	// RVA: 0x1CFCBFC Offset: 0x1CFCBFC VA: 0x1CFCBFC Slot: 13
	public virtual IAsyncResult BeginInvoke(ServerCertValidationCallback callback, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors, AsyncCallback __callback, object object) { }

	// RVA: 0x1CFCCAC Offset: 0x1CFCCAC VA: 0x1CFCCAC Slot: 14
	public virtual bool EndInvoke(IAsyncResult result) { }
}

// Namespace: Mono.Net.Security
