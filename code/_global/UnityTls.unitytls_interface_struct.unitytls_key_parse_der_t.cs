// namespace: (global)
// kind: class
// source: dump.cs lines 208066-208084

public sealed class UnityTls.unitytls_interface_struct.unitytls_key_parse_der_t : MulticastDelegate // TypeDefIndex: 2474
{
	// Methods

	// RVA: 0x1CFE948 Offset: 0x1CFE948 VA: 0x1CFE948
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFE958 Offset: 0x1CFE958 VA: 0x1CFE958 Slot: 12
	public virtual UnityTls.unitytls_key* Invoke(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFEC2C Offset: 0x1CFEC2C VA: 0x1CFEC2C Slot: 13
	public virtual IAsyncResult BeginInvoke(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1CFECEC Offset: 0x1CFECEC VA: 0x1CFECEC Slot: 14
	public virtual UnityTls.unitytls_key* EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2A54 Offset: 0xDA2A54 VA: 0xDA2A54
