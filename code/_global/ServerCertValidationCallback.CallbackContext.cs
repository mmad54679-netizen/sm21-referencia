// namespace: (global)
// kind: class
// source: dump.cs lines 220910-220925

private class ServerCertValidationCallback.CallbackContext // TypeDefIndex: 2893
{
	// Fields
	internal readonly object request; // 0x10
	internal readonly X509Certificate certificate; // 0x18
	internal readonly X509Chain chain; // 0x20
	internal readonly SslPolicyErrors sslPolicyErrors; // 0x28
	internal bool result; // 0x2C

	// Methods

	// RVA: 0x1DE789C Offset: 0x1DE789C VA: 0x1DE789C
	internal void .ctor(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }
}

// Namespace: System.Net
