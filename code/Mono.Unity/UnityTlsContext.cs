// namespace: Mono.Unity
// kind: class
// source: dump.cs lines 208578-208667

internal class UnityTlsContext : MobileTlsContext // TypeDefIndex: 2501
{
	// Fields
	private UnityTls.unitytls_tlsctx* tlsContext; // 0x58
	private UnityTls.unitytls_x509list* requestedClientCertChain; // 0x60
	private UnityTls.unitytls_key* requestedClientKey; // 0x68
	private UnityTls.unitytls_tlsctx_read_callback readCallback; // 0x70
	private UnityTls.unitytls_tlsctx_write_callback writeCallback; // 0x78
	private UnityTls.unitytls_tlsctx_certificate_callback certificateCallback; // 0x80
	private UnityTls.unitytls_tlsctx_x509verify_callback verifyCallback; // 0x88
	private X509Certificate localClientCertificate; // 0x90
	private X509Certificate remoteCertificate; // 0x98
	private MonoTlsConnectionInfo connectioninfo; // 0xA0
	private bool isAuthenticated; // 0xA8
	private bool hasContext; // 0xA9
	private bool closedGraceful; // 0xAA
	private byte[] writeBuffer; // 0xB0
	private byte[] readBuffer; // 0xB8
	private GCHandle handle; // 0xC0
	private Exception lastException; // 0xC8

	// Properties
	public override bool IsAuthenticated { get; }
	internal override X509Certificate LocalClientCertificate { get; }

	// Methods

	// RVA: 0x1D05158 Offset: 0x1D05158 VA: 0x1D05158
	public void .ctor(MobileAuthenticatedStream parent, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert) { }

	// RVA: 0x1D05714 Offset: 0x1D05714 VA: 0x1D05714
	private static void ExtractNativeKeyAndChainFromManagedCertificate(X509Certificate cert, UnityTls.unitytls_errorstate* errorState, out UnityTls.unitytls_x509list* nativeCertChain, out UnityTls.unitytls_key* nativeKey) { }

	// RVA: 0x1D05A18 Offset: 0x1D05A18 VA: 0x1D05A18 Slot: 5
	public override bool get_IsAuthenticated() { }

	// RVA: 0x1D05A20 Offset: 0x1D05A20 VA: 0x1D05A20 Slot: 9
	internal override X509Certificate get_LocalClientCertificate() { }

	// RVA: 0x1D05A28 Offset: 0x1D05A28 VA: 0x1D05A28 Slot: 10
	public override ValueTuple<int, bool> Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1D05BC8 Offset: 0x1D05BC8 VA: 0x1D05BC8 Slot: 11
	public override ValueTuple<int, bool> Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1D05D60 Offset: 0x1D05D60 VA: 0x1D05D60 Slot: 12
	public override void Shutdown() { }

	// RVA: 0x1D05E28 Offset: 0x1D05E28 VA: 0x1D05E28 Slot: 13
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1D05E9C Offset: 0x1D05E9C VA: 0x1D05E9C Slot: 6
	public override void StartHandshake() { }

	// RVA: 0x1D0600C Offset: 0x1D0600C VA: 0x1D0600C Slot: 7
	public override bool ProcessHandshake() { }

	// RVA: 0x1D06160 Offset: 0x1D06160 VA: 0x1D06160 Slot: 8
	public override void FinishHandshake() { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDA4424 Offset: 0xDA4424 VA: 0xDA4424
	// RVA: 0x1D04E20 Offset: 0x1D04E20 VA: 0x1D04E20
	private static IntPtr WriteCallback(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D0625C Offset: 0x1D0625C VA: 0x1D0625C
	private IntPtr WriteCallback(byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDA4488 Offset: 0xDA4488 VA: 0xDA4488
	// RVA: 0x1D04EF0 Offset: 0x1D04EF0 VA: 0x1D04EF0
	private static IntPtr ReadCallback(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D064A4 Offset: 0x1D064A4 VA: 0x1D064A4
	private IntPtr ReadCallback(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDA44EC Offset: 0xDA44EC VA: 0xDA44EC
	// RVA: 0x1D04FC0 Offset: 0x1D04FC0 VA: 0x1D04FC0
	private static UnityTls.unitytls_x509verify_result VerifyCallback(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D06774 Offset: 0x1D06774 VA: 0x1D06774
	private UnityTls.unitytls_x509verify_result VerifyCallback(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDA4550 Offset: 0xDA4550 VA: 0xDA4550
	// RVA: 0x1D05088 Offset: 0x1D05088 VA: 0x1D05088
	private static void CertificateCallback(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D068BC Offset: 0x1D068BC VA: 0x1D068BC
	private void CertificateCallback(UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState) { }
}

// Namespace: Mono.Unity
