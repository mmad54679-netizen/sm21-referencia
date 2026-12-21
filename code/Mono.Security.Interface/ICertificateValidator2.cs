// namespace: Mono.Security.Interface
// kind: interface
// source: dump.cs lines 171472-171480

internal interface ICertificateValidator2 : ICertificateValidator // TypeDefIndex: 1648
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ValidationResult ValidateCertificate(string targetHost, bool serverMode, X509Certificate leaf, X509Chain chain);
}

// Namespace: Mono.Security.Interface
