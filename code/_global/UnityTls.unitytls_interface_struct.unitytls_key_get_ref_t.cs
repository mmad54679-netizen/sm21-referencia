// namespace: (global)
// kind: class
// source: dump.cs lines 208047-208065

public sealed class UnityTls.unitytls_interface_struct.unitytls_key_get_ref_t : MulticastDelegate // TypeDefIndex: 2473
{
	// Methods

	// RVA: 0x1CFE664 Offset: 0x1CFE664 VA: 0x1CFE664
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFE674 Offset: 0x1CFE674 VA: 0x1CFE674 Slot: 12
	public virtual UnityTls.unitytls_key_ref Invoke(UnityTls.unitytls_key* key, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1CFE8EC Offset: 0x1CFE8EC VA: 0x1CFE8EC Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_key* key, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1CFE91C Offset: 0x1CFE91C VA: 0x1CFE91C Slot: 14
	public virtual UnityTls.unitytls_key_ref EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2A40 Offset: 0xDA2A40 VA: 0xDA2A40
