// namespace: (global)
// kind: class
// source: dump.cs lines 208313-208331

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_create_client_t : MulticastDelegate // TypeDefIndex: 2487
{
	// Methods

	// RVA: 0x1CFF3F0 Offset: 0x1CFF3F0 VA: 0x1CFF3F0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFF400 Offset: 0x1CFF400 VA: 0x1CFF400 Slot: 12
	public virtual UnityTls.unitytls_tlsctx* Invoke(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, byte* cn, IntPtr cnLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFF7C8 Offset: 0x1CFF7C8 VA: 0x1CFF7C8 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx_protocolrange supportedProtocols, UnityTls.unitytls_tlsctx_callbacks callbacks, byte* cn, IntPtr cnLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1CFF8A8 Offset: 0x1CFF8A8 VA: 0x1CFF8A8 Slot: 14
	public virtual UnityTls.unitytls_tlsctx* EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B58 Offset: 0xDA2B58 VA: 0xDA2B58
