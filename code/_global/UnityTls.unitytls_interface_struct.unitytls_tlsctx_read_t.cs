// namespace: (global)
// kind: class
// source: dump.cs lines 208484-208502

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_read_t : MulticastDelegate // TypeDefIndex: 2496
{
	// Methods

	// RVA: 0x1D00B7C Offset: 0x1D00B7C VA: 0x1D00B7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D00B8C Offset: 0x1D00B8C VA: 0x1D00B8C Slot: 12
	public virtual IntPtr Invoke(UnityTls.unitytls_tlsctx* ctx, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D00E38 Offset: 0x1D00E38 VA: 0x1D00E38 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D00EE0 Offset: 0x1D00EE0 VA: 0x1D00EE0 Slot: 14
	public virtual IntPtr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2C0C Offset: 0xDA2C0C VA: 0xDA2C0C
