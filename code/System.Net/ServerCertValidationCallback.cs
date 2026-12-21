// namespace: System.Net
// kind: class
// source: dump.cs lines 220891-220909

internal class ServerCertValidationCallback // TypeDefIndex: 2892
{
	// Fields
	private readonly RemoteCertificateValidationCallback m_ValidationCallback; // 0x10
	private readonly ExecutionContext m_Context; // 0x18

	// Methods

	// RVA: 0x1DE7620 Offset: 0x1DE7620 VA: 0x1DE7620
	internal void .ctor(RemoteCertificateValidationCallback validationCallback) { }

	// RVA: 0x1DE76A8 Offset: 0x1DE76A8 VA: 0x1DE76A8
	internal void Callback(object state) { }

	// RVA: 0x1DE7758 Offset: 0x1DE7758 VA: 0x1DE7758
	internal bool Invoke(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }
}

// Namespace: 
