// namespace: (global)
// kind: class
// source: dump.cs lines 208332-208350

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_server_require_client_authentication_t : MulticastDelegate // TypeDefIndex: 2488
{
	// Methods

	// RVA: 0x1D00F0C Offset: 0x1D00F0C VA: 0x1D00F0C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D00F1C Offset: 0x1D00F1C VA: 0x1D00F1C Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_x509list_ref clientAuthCAList, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D011A8 Offset: 0x1D011A8 VA: 0x1D011A8 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_x509list_ref clientAuthCAList, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D01248 Offset: 0x1D01248 VA: 0x1D01248 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B6C Offset: 0xDA2B6C VA: 0xDA2B6C
