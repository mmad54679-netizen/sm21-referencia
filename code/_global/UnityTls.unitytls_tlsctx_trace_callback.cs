// namespace: (global)
// kind: class
// source: dump.cs lines 207899-207917

public sealed class UnityTls.unitytls_tlsctx_trace_callback : MulticastDelegate // TypeDefIndex: 2466
{
	// Methods

	// RVA: 0x1D0400C Offset: 0x1D0400C VA: 0x1D0400C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D0401C Offset: 0x1D0401C VA: 0x1D0401C Slot: 12
	public virtual void Invoke(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* traceMessage, IntPtr traceMessageLen) { }

	// RVA: 0x1D042C0 Offset: 0x1D042C0 VA: 0x1D042C0 Slot: 13
	public virtual IAsyncResult BeginInvoke(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* traceMessage, IntPtr traceMessageLen, AsyncCallback callback, object object) { }

	// RVA: 0x1D0436C Offset: 0x1D0436C VA: 0x1D0436C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA29DC Offset: 0xDA29DC VA: 0xDA29DC
