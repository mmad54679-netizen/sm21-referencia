// namespace: (global)
// kind: class
// source: dump.cs lines 207861-207879

public sealed class UnityTls.unitytls_tlsctx_write_callback : MulticastDelegate // TypeDefIndex: 2464
{
	// Methods

	// RVA: 0x1D04378 Offset: 0x1D04378 VA: 0x1D04378
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D04388 Offset: 0x1D04388 VA: 0x1D04388 Slot: 12
	public virtual IntPtr Invoke(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D04634 Offset: 0x1D04634 VA: 0x1D04634 Slot: 13
	public virtual IAsyncResult BeginInvoke(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D046DC Offset: 0x1D046DC VA: 0x1D046DC Slot: 14
	public virtual IntPtr EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA29B4 Offset: 0xDA29B4 VA: 0xDA29B4
