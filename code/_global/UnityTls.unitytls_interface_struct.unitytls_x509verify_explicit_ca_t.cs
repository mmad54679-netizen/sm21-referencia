// namespace: (global)
// kind: class
// source: dump.cs lines 208275-208293

public sealed class UnityTls.unitytls_interface_struct.unitytls_x509verify_explicit_ca_t : MulticastDelegate // TypeDefIndex: 2485
{
	// Methods

	// RVA: 0x1D0342C Offset: 0x1D0342C VA: 0x1D0342C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D0343C Offset: 0x1D0343C VA: 0x1D0343C Slot: 12
	public virtual UnityTls.unitytls_x509verify_result Invoke(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_x509list_ref trustCA, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D03764 Offset: 0x1D03764 VA: 0x1D03764 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_x509list_ref trustCA, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D03844 Offset: 0x1D03844 VA: 0x1D03844 Slot: 14
	public virtual UnityTls.unitytls_x509verify_result EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B30 Offset: 0xDA2B30 VA: 0xDA2B30
