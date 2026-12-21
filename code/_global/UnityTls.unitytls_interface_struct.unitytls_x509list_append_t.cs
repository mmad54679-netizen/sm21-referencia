// namespace: (global)
// kind: class
// source: dump.cs lines 208199-208217

public sealed class UnityTls.unitytls_interface_struct.unitytls_x509list_append_t : MulticastDelegate // TypeDefIndex: 2481
{
	// Methods

	// RVA: 0x1D023E0 Offset: 0x1D023E0 VA: 0x1D023E0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D023F0 Offset: 0x1D023F0 VA: 0x1D023F0 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_x509list* list, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D0267C Offset: 0x1D0267C VA: 0x1D0267C Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_x509list* list, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D0271C Offset: 0x1D0271C VA: 0x1D0271C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2AE0 Offset: 0xDA2AE0 VA: 0xDA2AE0
