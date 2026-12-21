// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209565-209613

internal class ChainValidationHelper : ICertificateValidator2, ICertificateValidator // TypeDefIndex: 2535
{
	// Fields
	private readonly object sender; // 0x10
	private readonly MonoTlsSettings settings; // 0x18
	private readonly MonoTlsProvider provider; // 0x20
	private readonly ServerCertValidationCallback certValidationCallback; // 0x28
	private readonly LocalCertSelectionCallback certSelectionCallback; // 0x30
	private readonly ServerCertValidationCallbackWrapper callbackWrapper; // 0x38
	private readonly MonoTlsStream tlsStream; // 0x40
	private readonly HttpWebRequest request; // 0x48

	// Properties
	public MonoTlsSettings Settings { get; }

	// Methods

	// RVA: 0x1CF70FC Offset: 0x1CF70FC VA: 0x1CF70FC
	internal static ICertificateValidator GetInternalValidator(MonoTlsProvider provider, MonoTlsSettings settings) { }

	// RVA: 0x1CF73E8 Offset: 0x1CF73E8 VA: 0x1CF73E8
	internal static ChainValidationHelper Create(MonoTlsProvider provider, ref MonoTlsSettings settings, MonoTlsStream stream) { }

	// RVA: 0x1CF71A4 Offset: 0x1CF71A4 VA: 0x1CF71A4
	private void .ctor(MonoTlsProvider provider, MonoTlsSettings settings, bool cloneSettings, MonoTlsStream stream, ServerCertValidationCallbackWrapper callbackWrapper) { }

	// RVA: 0x1CF765C Offset: 0x1CF765C VA: 0x1CF765C
	private static X509Certificate DefaultSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers) { }

	// RVA: 0x1CF76A8 Offset: 0x1CF76A8 VA: 0x1CF76A8 Slot: 5
	public MonoTlsSettings get_Settings() { }

	// RVA: 0x1CF76B0 Offset: 0x1CF76B0 VA: 0x1CF76B0 Slot: 6
	public bool SelectClientCertificate(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers, out X509Certificate clientCertificate) { }

	// RVA: 0x1CF76F0 Offset: 0x1CF76F0 VA: 0x1CF76F0 Slot: 7
	public ValidationResult ValidateCertificate(string host, bool serverMode, X509CertificateCollection certs) { }

	// RVA: 0x1CF7904 Offset: 0x1CF7904 VA: 0x1CF7904 Slot: 4
	public ValidationResult ValidateCertificate(string host, bool serverMode, X509Certificate leaf, X509Chain chain) { }

	// RVA: 0x1CF7854 Offset: 0x1CF7854 VA: 0x1CF7854
	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors) { }

	// RVA: 0x1CF7A38 Offset: 0x1CF7A38 VA: 0x1CF7A38
	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, ref X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors) { }
}

// Namespace: Mono.Net.Security
