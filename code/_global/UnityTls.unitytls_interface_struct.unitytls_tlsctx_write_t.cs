// namespace: (global)
// kind: class
// source: dump.cs lines 208503-208521

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_write_t : MulticastDelegate // TypeDefIndex: 2497
{
	// Methods

	// RVA: 0x1D01E98 Offset: 0x1D01E98 VA: 0x1D01E98
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D01EA8 Offset: 0x1D01EA8 VA: 0x1D01EA8 Slot: 12
	public virtual IntPtr Invoke(UnityTls.unitytls_tlsctx* ctx, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D02154 Offset: 0x1D02154 VA: 0x1D02154 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D021FC Offset: 0x1D021FC VA: 0x1D021FC Slot: 14
	public virtual IntPtr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2C20 Offset: 0xDA2C20 VA: 0xDA2C20
