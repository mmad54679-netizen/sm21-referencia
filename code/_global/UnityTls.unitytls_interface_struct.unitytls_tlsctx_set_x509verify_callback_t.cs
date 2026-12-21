// namespace: (global)
// kind: class
// source: dump.cs lines 208389-208407

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_x509verify_callback_t : MulticastDelegate // TypeDefIndex: 2491
{
	// Methods

	// RVA: 0x1D01BA4 Offset: 0x1D01BA4 VA: 0x1D01BA4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D01BB4 Offset: 0x1D01BB4 VA: 0x1D01BB4 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D01E58 Offset: 0x1D01E58 VA: 0x1D01E58 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D01E8C Offset: 0x1D01E8C VA: 0x1D01E8C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2BA8 Offset: 0xDA2BA8 VA: 0xDA2BA8
