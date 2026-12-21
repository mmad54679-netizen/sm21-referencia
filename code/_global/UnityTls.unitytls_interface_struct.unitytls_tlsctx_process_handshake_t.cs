// namespace: (global)
// kind: class
// source: dump.cs lines 208465-208483

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_process_handshake_t : MulticastDelegate // TypeDefIndex: 2495
{
	// Methods

	// RVA: 0x1D00898 Offset: 0x1D00898 VA: 0x1D00898
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D008A8 Offset: 0x1D008A8 VA: 0x1D008A8 Slot: 12
	public virtual UnityTls.unitytls_x509verify_result Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D00B20 Offset: 0x1D00B20 VA: 0x1D00B20 Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D00B50 Offset: 0x1D00B50 VA: 0x1D00B50 Slot: 14
	public virtual UnityTls.unitytls_x509verify_result EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2BF8 Offset: 0xDA2BF8 VA: 0xDA2BF8
