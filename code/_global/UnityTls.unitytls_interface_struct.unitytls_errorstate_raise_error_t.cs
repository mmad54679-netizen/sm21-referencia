// namespace: (global)
// kind: class
// source: dump.cs lines 208028-208046

public sealed class UnityTls.unitytls_interface_struct.unitytls_errorstate_raise_error_t : MulticastDelegate // TypeDefIndex: 2472
{
	// Methods

	// RVA: 0x1CFE0AC Offset: 0x1CFE0AC VA: 0x1CFE0AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFE0BC Offset: 0x1CFE0BC VA: 0x1CFE0BC Slot: 12
	public virtual void Invoke(UnityTls.unitytls_errorstate* errorState, UnityTls.unitytls_error_code errorCode) { }

	// RVA: 0x1CFE32C Offset: 0x1CFE32C VA: 0x1CFE32C Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_errorstate* errorState, UnityTls.unitytls_error_code errorCode, AsyncCallback callback, object object) { }

	// RVA: 0x1CFE3C8 Offset: 0x1CFE3C8 VA: 0x1CFE3C8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2A2C Offset: 0xDA2A2C VA: 0xDA2A2C
