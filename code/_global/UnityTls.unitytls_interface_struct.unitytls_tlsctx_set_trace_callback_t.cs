// namespace: (global)
// kind: class
// source: dump.cs lines 208370-208388

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_trace_callback_t : MulticastDelegate // TypeDefIndex: 2490
{
	// Methods

	// RVA: 0x1D018B0 Offset: 0x1D018B0 VA: 0x1D018B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D018C0 Offset: 0x1D018C0 VA: 0x1D018C0 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_trace_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D01B64 Offset: 0x1D01B64 VA: 0x1D01B64 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_tlsctx_trace_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D01B98 Offset: 0x1D01B98 VA: 0x1D01B98 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B94 Offset: 0xDA2B94 VA: 0xDA2B94
