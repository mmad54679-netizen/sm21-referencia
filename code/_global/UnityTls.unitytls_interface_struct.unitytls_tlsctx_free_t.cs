// namespace: (global)
// kind: class
// source: dump.cs lines 208541-208559

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_free_t : MulticastDelegate // TypeDefIndex: 2499
{
	// Methods

	// RVA: 0x1CFFD84 Offset: 0x1CFFD84 VA: 0x1CFFD84
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CFFD94 Offset: 0x1CFFD94 VA: 0x1CFFD94 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx) { }

	// RVA: 0x1CFFFE4 Offset: 0x1CFFFE4 VA: 0x1CFFFE4 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, AsyncCallback callback, object object) { }

	// RVA: 0x1D00008 Offset: 0x1D00008 VA: 0x1D00008 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2C48 Offset: 0xDA2C48 VA: 0xDA2C48
