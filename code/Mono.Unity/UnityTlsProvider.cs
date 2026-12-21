// namespace: Mono.Unity
// kind: class
// source: dump.cs lines 208689-208736

internal class UnityTlsProvider : MonoTlsProvider // TypeDefIndex: 2503
{
	// Properties
	public override string Name { get; }
	public override Guid ID { get; }
	public override bool SupportsSslStream { get; }
	public override bool SupportsMonoExtensions { get; }
	public override bool SupportsConnectionInfo { get; }
	internal override bool SupportsCleanShutdown { get; }
	public override SslProtocols SupportedProtocols { get; }

	// Methods

	// RVA: 0x2261004 Offset: 0x2261004 VA: 0x2261004 Slot: 5
	public override string get_Name() { }

	// RVA: 0x226104C Offset: 0x226104C VA: 0x226104C Slot: 4
	public override Guid get_ID() { }

	// RVA: 0x22610B4 Offset: 0x22610B4 VA: 0x22610B4 Slot: 6
	public override bool get_SupportsSslStream() { }

	// RVA: 0x22610BC Offset: 0x22610BC VA: 0x22610BC Slot: 8
	public override bool get_SupportsMonoExtensions() { }

	// RVA: 0x22610C4 Offset: 0x22610C4 VA: 0x22610C4 Slot: 7
	public override bool get_SupportsConnectionInfo() { }

	// RVA: 0x22610CC Offset: 0x22610CC VA: 0x22610CC Slot: 13
	internal override bool get_SupportsCleanShutdown() { }

	// RVA: 0x22610D4 Offset: 0x22610D4 VA: 0x22610D4 Slot: 9
	public override SslProtocols get_SupportedProtocols() { }

	// RVA: 0x22610DC Offset: 0x22610DC VA: 0x22610DC Slot: 10
	public override IMonoSslStream CreateSslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsSettings settings) { }

	// RVA: 0x22610F4 Offset: 0x22610F4 VA: 0x22610F4 Slot: 11
	internal override IMonoSslStream CreateSslStreamInternal(SslStream sslStream, Stream innerStream, bool leaveInnerStreamOpen, MonoTlsSettings settings) { }

	// RVA: 0x226122C Offset: 0x226122C VA: 0x226122C Slot: 12
	internal override bool ValidateCertificate(ICertificateValidator2 validator, string targetHost, bool serverMode, X509CertificateCollection certificates, bool wantsChain, ref X509Chain chain, ref MonoSslPolicyErrors errors, ref int status11) { }

	// RVA: 0x22617AC Offset: 0x22617AC VA: 0x22617AC
	public void .ctor() { }
}

// Namespace: Mono.Unity
