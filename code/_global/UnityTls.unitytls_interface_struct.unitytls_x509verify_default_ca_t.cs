// namespace: (global)
// kind: class
// source: dump.cs lines 208256-208274

public sealed class UnityTls.unitytls_interface_struct.unitytls_x509verify_default_ca_t : MulticastDelegate // TypeDefIndex: 2484
{
	// Methods

	// RVA: 0x1D03024 Offset: 0x1D03024 VA: 0x1D03024
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D03034 Offset: 0x1D03034 VA: 0x1D03034 Slot: 12
	public virtual UnityTls.unitytls_x509verify_result Invoke(UnityTls.unitytls_x509list_ref chain, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D03334 Offset: 0x1D03334 VA: 0x1D03334 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_x509list_ref chain, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509verify_callback cb, void* userData, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D03400 Offset: 0x1D03400 VA: 0x1D03400 Slot: 14
	public virtual UnityTls.unitytls_x509verify_result EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2B1C Offset: 0xDA2B1C VA: 0xDA2B1C
