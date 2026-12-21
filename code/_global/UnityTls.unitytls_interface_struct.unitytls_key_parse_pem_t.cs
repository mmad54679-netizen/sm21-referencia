// namespace: (global)
// kind: class
// source: dump.cs lines 208085-208103

public sealed class UnityTls.unitytls_interface_struct.unitytls_key_parse_pem_t : MulticastDelegate // TypeDefIndex: 2475
{
	// Methods

	// RVA: 0x1CFECF8 Offset: 0x1CFECF8 VA: 0x1CFECF8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFED08 Offset: 0x1CFED08 VA: 0x1CFED08 Slot: 12
	public virtual UnityTls.unitytls_key* Invoke(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFEFDC Offset: 0x1CFEFDC VA: 0x1CFEFDC Slot: 13
	public virtual IAsyncResult BeginInvoke(byte* buffer, IntPtr bufferLen, byte* password, IntPtr passwordLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1CFF09C Offset: 0x1CFF09C VA: 0x1CFF09C Slot: 14
	public virtual UnityTls.unitytls_key* EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2A68 Offset: 0xDA2A68 VA: 0xDA2A68
