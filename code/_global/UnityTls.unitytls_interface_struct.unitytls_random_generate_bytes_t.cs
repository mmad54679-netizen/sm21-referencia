// namespace: (global)
// kind: class
// source: dump.cs lines 208560-208577

public sealed class UnityTls.unitytls_interface_struct.unitytls_random_generate_bytes_t : MulticastDelegate // TypeDefIndex: 2500
{
	// Methods

	// RVA: 0x1CFF0A8 Offset: 0x1CFF0A8 VA: 0x1CFF0A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFF0B8 Offset: 0x1CFF0B8 VA: 0x1CFF0B8 Slot: 12
	public virtual void Invoke(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFF344 Offset: 0x1CFF344 VA: 0x1CFF344 Slot: 13
	public virtual IAsyncResult BeginInvoke(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1CFF3E4 Offset: 0x1CFF3E4 VA: 0x1CFF3E4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: Mono.Unity
