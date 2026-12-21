// namespace: (global)
// kind: class
// source: dump.cs lines 208522-208540

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_notify_close_t : MulticastDelegate // TypeDefIndex: 2498
{
	// Methods

	// RVA: 0x1D005DC Offset: 0x1D005DC VA: 0x1D005DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D005EC Offset: 0x1D005EC VA: 0x1D005EC Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D0085C Offset: 0x1D0085C VA: 0x1D0085C Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D0088C Offset: 0x1D0088C VA: 0x1D0088C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2C34 Offset: 0xDA2C34 VA: 0xDA2C34
