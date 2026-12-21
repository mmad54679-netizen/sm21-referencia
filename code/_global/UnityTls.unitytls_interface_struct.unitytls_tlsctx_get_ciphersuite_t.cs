// namespace: (global)
// kind: class
// source: dump.cs lines 208427-208445

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_get_ciphersuite_t : MulticastDelegate // TypeDefIndex: 2493
{
	// Methods

	// RVA: 0x1D00014 Offset: 0x1D00014 VA: 0x1D00014
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D00024 Offset: 0x1D00024 VA: 0x1D00024 Slot: 12
	public virtual UnityTls.unitytls_ciphersuite Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D0029C Offset: 0x1D0029C VA: 0x1D0029C Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D002CC Offset: 0x1D002CC VA: 0x1D002CC Slot: 14
	public virtual UnityTls.unitytls_ciphersuite EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2BD0 Offset: 0xDA2BD0 VA: 0xDA2BD0
