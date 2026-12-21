// namespace: (global)
// kind: class
// source: dump.cs lines 208161-208179

public sealed class UnityTls.unitytls_interface_struct.unitytls_x509list_get_x509_t : MulticastDelegate // TypeDefIndex: 2479
{
	// Methods

	// RVA: 0x1D02F34 Offset: 0x1D02F34 VA: 0x1D02F34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFD6B4 Offset: 0x1CFD6B4 VA: 0x1CFD6B4 Slot: 12
	public virtual UnityTls.unitytls_x509_ref Invoke(UnityTls.unitytls_x509list_ref list, IntPtr index, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D02F44 Offset: 0x1D02F44 VA: 0x1D02F44 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_x509list_ref list, IntPtr index, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D02FF8 Offset: 0x1D02FF8 VA: 0x1D02FF8 Slot: 14
	public virtual UnityTls.unitytls_x509_ref EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2AB8 Offset: 0xDA2AB8 VA: 0xDA2AB8
