// namespace: Mono.Unity
// kind: class
// source: dump.cs lines 208668-208688

internal static class UnityTlsConversions // TypeDefIndex: 2502
{
	// Methods

	// RVA: 0x2260904 Offset: 0x2260904 VA: 0x2260904
	public static UnityTls.unitytls_protocol GetMinProtocol(SslProtocols protocols) { }

	// RVA: 0x2260A28 Offset: 0x2260A28 VA: 0x2260A28
	public static UnityTls.unitytls_protocol GetMaxProtocol(SslProtocols protocols) { }

	// RVA: 0x2260B4C Offset: 0x2260B4C VA: 0x2260B4C
	public static TlsProtocols ConvertProtocolVersion(UnityTls.unitytls_protocol protocol) { }

	// RVA: 0x2260B6C Offset: 0x2260B6C VA: 0x2260B6C
	public static AlertDescription VerifyResultToAlertDescription(UnityTls.unitytls_x509verify_result verifyResult, AlertDescription defaultAlert = 80) { }

	// RVA: 0x2260F44 Offset: 0x2260F44 VA: 0x2260F44
	public static MonoSslPolicyErrors VerifyResultToPolicyErrror(UnityTls.unitytls_x509verify_result verifyResult) { }
}

// Namespace: Mono.Unity
