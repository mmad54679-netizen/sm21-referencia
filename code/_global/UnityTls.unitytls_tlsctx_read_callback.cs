// namespace: (global)
// kind: class
// source: dump.cs lines 207880-207898

public sealed class UnityTls.unitytls_tlsctx_read_callback : MulticastDelegate // TypeDefIndex: 2465
{
	// Methods

	// RVA: 0x1D03C7C Offset: 0x1D03C7C VA: 0x1D03C7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D03C8C Offset: 0x1D03C8C VA: 0x1D03C8C Slot: 12
	public virtual IntPtr Invoke(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D03F38 Offset: 0x1D03F38 VA: 0x1D03F38 Slot: 13
	public virtual IAsyncResult BeginInvoke(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D03FE0 Offset: 0x1D03FE0 VA: 0x1D03FE0 Slot: 14
	public virtual IntPtr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA29C8 Offset: 0xDA29C8 VA: 0xDA29C8
