// namespace: (global)
// kind: class
// source: dump.cs lines 208218-208236

public sealed class UnityTls.unitytls_interface_struct.unitytls_x509list_append_der_t : MulticastDelegate // TypeDefIndex: 2482
{
	// Methods

	// RVA: 0x1D0231C Offset: 0x1D0231C VA: 0x1D0231C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFD230 Offset: 0x1CFD230 VA: 0x1CFD230 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_x509list* list, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D0232C Offset: 0x1D0232C VA: 0x1D0232C Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_x509list* list, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D023D4 Offset: 0x1D023D4 VA: 0x1D023D4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2AF4 Offset: 0xDA2AF4 VA: 0xDA2AF4
