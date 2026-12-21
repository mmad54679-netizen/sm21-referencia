// namespace: (global)
// kind: class
// source: dump.cs lines 208104-208122

public sealed class UnityTls.unitytls_interface_struct.unitytls_key_free_t : MulticastDelegate // TypeDefIndex: 2476
{
	// Methods

	// RVA: 0x1CFE3D4 Offset: 0x1CFE3D4 VA: 0x1CFE3D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFE3E4 Offset: 0x1CFE3E4 VA: 0x1CFE3E4 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_key* key) { }

	// RVA: 0x1CFE634 Offset: 0x1CFE634 VA: 0x1CFE634 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_key* key, AsyncCallback callback, object object) { }

	// RVA: 0x1CFE658 Offset: 0x1CFE658 VA: 0x1CFE658 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2A7C Offset: 0xDA2A7C VA: 0xDA2A7C
