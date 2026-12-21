// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 210051-210091

internal class MonoTlsStream // TypeDefIndex: 2545
{
	// Fields
	private readonly MonoTlsProvider provider; // 0x10
	private readonly NetworkStream networkStream; // 0x18
	private readonly HttpWebRequest request; // 0x20
	private readonly MonoTlsSettings settings; // 0x28
	private IMonoSslStream sslStream; // 0x30
	private WebExceptionStatus status; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDA426C Offset: 0xDA426C VA: 0xDA426C
	private bool <CertificateValidationFailed>k__BackingField; // 0x3C

	// Properties
	internal HttpWebRequest Request { get; }
	internal WebExceptionStatus ExceptionStatus { get; }
	internal bool CertificateValidationFailed { get; set; }

	// Methods

	// RVA: 0x1CFC48C Offset: 0x1CFC48C VA: 0x1CFC48C
	internal HttpWebRequest get_Request() { }

	// RVA: 0x1CFC494 Offset: 0x1CFC494 VA: 0x1CFC494
	internal WebExceptionStatus get_ExceptionStatus() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA49C0 Offset: 0xDA49C0 VA: 0xDA49C0
	// RVA: 0x1CFC49C Offset: 0x1CFC49C VA: 0x1CFC49C
	internal bool get_CertificateValidationFailed() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA49D0 Offset: 0xDA49D0 VA: 0xDA49D0
	// RVA: 0x1CFC4A4 Offset: 0x1CFC4A4 VA: 0x1CFC4A4
	internal void set_CertificateValidationFailed(bool value) { }

	// RVA: 0x1CFC4B0 Offset: 0x1CFC4B0 VA: 0x1CFC4B0
	public void .ctor(HttpWebRequest request, NetworkStream networkStream) { }

	// RVA: 0x1CFC564 Offset: 0x1CFC564 VA: 0x1CFC564
	internal Stream CreateStream(byte[] buffer) { }
}

// Namespace: Mono.Net.Security
