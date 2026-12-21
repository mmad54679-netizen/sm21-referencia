// namespace: (global)
// kind: class
// source: dump.cs lines 208294-208312

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_server_t : MulticastDelegate // TypeDefIndex: 2486
{
	// Methods

	// RVA: 0x1CFF8B4 Offset: 0x1CFF8B4 VA: 0x1CFF8B4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFF8C4 Offset: 0x1CFF8C4 VA: 0x1CFF8C4 Slot: 12
	public virtual UnityTls.unitytls_tlsctx* Invoke(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFFC8C Offset: 0x1CFFC8C VA: 0x1CFFC8C Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1CFFD78 Offset: 0x1CFFD78 VA: 0x1CFFD78 Slot: 14
	public virtual UnityTls.unitytls_tlsctx* EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B44 Offset: 0xDA2B44 VA: 0xDA2B44
