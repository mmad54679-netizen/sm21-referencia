// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209919-210012

internal abstract class MobileTlsContext : IDisposable // TypeDefIndex: 2543
{
	// Fields
	private MobileAuthenticatedStream parent; // 0x10
	private bool serverMode; // 0x18
	private string targetHost; // 0x20
	private string serverName; // 0x28
	private SslProtocols enabledProtocols; // 0x30
	private X509Certificate serverCertificate; // 0x38
	private X509CertificateCollection clientCertificates; // 0x40
	private bool askForClientCert; // 0x48
	private ICertificateValidator2 certificateValidator; // 0x50

	// Properties
	internal MobileAuthenticatedStream Parent { get; }
	public MonoTlsSettings Settings { get; }
	public abstract bool IsAuthenticated { get; }
	public bool IsServer { get; }
	protected string TargetHost { get; }
	protected string ServerName { get; }
	protected X509CertificateCollection ClientCertificates { get; }
	internal X509Certificate LocalServerCertificate { get; }
	internal abstract X509Certificate LocalClientCertificate { get; }

	// Methods

	// RVA: 0x1CFB028 Offset: 0x1CFB028 VA: 0x1CFB028
	public void .ctor(MobileAuthenticatedStream parent, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert) { }

	// RVA: 0x1CFB158 Offset: 0x1CFB158 VA: 0x1CFB158
	internal MobileAuthenticatedStream get_Parent() { }

	// RVA: 0x1CFB160 Offset: 0x1CFB160 VA: 0x1CFB160
	public MonoTlsSettings get_Settings() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool get_IsAuthenticated();

	// RVA: 0x1CFB17C Offset: 0x1CFB17C VA: 0x1CFB17C
	public bool get_IsServer() { }

	// RVA: 0x1CFB184 Offset: 0x1CFB184 VA: 0x1CFB184
	protected string get_TargetHost() { }

	// RVA: 0x1CFB18C Offset: 0x1CFB18C VA: 0x1CFB18C
	protected string get_ServerName() { }

	// RVA: 0x1CFB194 Offset: 0x1CFB194 VA: 0x1CFB194
	protected X509CertificateCollection get_ClientCertificates() { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void StartHandshake();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool ProcessHandshake();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void FinishHandshake();

	// RVA: 0x1CFB19C Offset: 0x1CFB19C VA: 0x1CFB19C
	internal X509Certificate get_LocalServerCertificate() { }

	// RVA: -1 Offset: -1 Slot: 9
	internal abstract X509Certificate get_LocalClientCertificate();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract ValueTuple<int, bool> Read(byte[] buffer, int offset, int count);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract ValueTuple<int, bool> Write(byte[] buffer, int offset, int count);

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void Shutdown();

	// RVA: 0x1CFB1A4 Offset: 0x1CFB1A4 VA: 0x1CFB1A4
	protected bool ValidateCertificate(X509Certificate leaf, X509Chain chain) { }

	// RVA: 0x1CFB2AC Offset: 0x1CFB2AC VA: 0x1CFB2AC
	protected bool ValidateCertificate(X509CertificateCollection certificates) { }

	// RVA: 0x1CFB3A8 Offset: 0x1CFB3A8 VA: 0x1CFB3A8
	protected X509Certificate SelectClientCertificate(X509Certificate serverCertificate, string[] acceptableIssuers) { }

	// RVA: 0x1CF9558 Offset: 0x1CF9558 VA: 0x1CF9558 Slot: 4
	public void Dispose() { }

	// RVA: 0x1CFB524 Offset: 0x1CFB524 VA: 0x1CFB524 Slot: 13
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1CFB528 Offset: 0x1CFB528 VA: 0x1CFB528 Slot: 1
	protected override void Finalize() { }
}

// Namespace: Mono.Net.Security
