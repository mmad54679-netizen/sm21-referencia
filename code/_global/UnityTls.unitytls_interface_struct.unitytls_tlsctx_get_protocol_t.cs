// namespace: (global)
// kind: class
// source: dump.cs lines 208446-208464

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_protocol_t : MulticastDelegate // TypeDefIndex: 2494
{
	// Methods

	// RVA: 0x1D002F8 Offset: 0x1D002F8 VA: 0x1D002F8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D00308 Offset: 0x1D00308 VA: 0x1D00308 Slot: 12
	public virtual UnityTls.unitytls_protocol Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D00580 Offset: 0x1D00580 VA: 0x1D00580 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D005B0 Offset: 0x1D005B0 VA: 0x1D005B0 Slot: 14
	public virtual UnityTls.unitytls_protocol EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2BE4 Offset: 0xDA2BE4 VA: 0xDA2BE4
