// namespace: (global)
// kind: class
// source: dump.cs lines 208351-208369

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_certificate_callback_t : MulticastDelegate // TypeDefIndex: 2489
{
	// Methods

	// RVA: 0x1D01254 Offset: 0x1D01254 VA: 0x1D01254
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D01264 Offset: 0x1D01264 VA: 0x1D01264 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_certificate_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D01508 Offset: 0x1D01508 VA: 0x1D01508 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_certificate_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D0153C Offset: 0x1D0153C VA: 0x1D0153C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B80 Offset: 0xDA2B80 VA: 0xDA2B80
