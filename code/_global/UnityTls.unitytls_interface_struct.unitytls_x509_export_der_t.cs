// namespace: (global)
// kind: class
// source: dump.cs lines 208123-208141

public sealed class UnityTls.unitytls_interface_struct.unitytls_x509_export_der_t : MulticastDelegate // TypeDefIndex: 2477
{
	// Methods

	// RVA: 0x1D02228 Offset: 0x1D02228 VA: 0x1D02228
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFD958 Offset: 0x1CFD958 VA: 0x1CFD958 Slot: 12
	public virtual IntPtr Invoke(UnityTls.unitytls_x509_ref cert, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D02238 Offset: 0x1D02238 VA: 0x1D02238 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_x509_ref cert, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D022F0 Offset: 0x1D022F0 VA: 0x1D022F0 Slot: 14
	public virtual IntPtr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2A90 Offset: 0xDA2A90 VA: 0xDA2A90
