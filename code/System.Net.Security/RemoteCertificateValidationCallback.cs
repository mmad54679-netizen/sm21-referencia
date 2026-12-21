// namespace: System.Net.Security
// kind: class
// source: dump.cs lines 224778-224796

public sealed class RemoteCertificateValidationCallback : MulticastDelegate // TypeDefIndex: 2972
{
	// Methods

	// RVA: 0x1DE618C Offset: 0x1DE618C VA: 0x1DE618C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DE619C Offset: 0x1DE619C VA: 0x1DE619C Slot: 12
	public virtual bool Invoke(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	// RVA: 0x1DE65E0 Offset: 0x1DE65E0 VA: 0x1DE65E0 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors, AsyncCallback callback, object object) { }

	// RVA: 0x1DE6690 Offset: 0x1DE6690 VA: 0x1DE6690 Slot: 14
	public virtual bool EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Net.Security
[FlagsAttribute] // RVA: 0xDA3C68 Offset: 0xDA3C68 VA: 0xDA3C68
