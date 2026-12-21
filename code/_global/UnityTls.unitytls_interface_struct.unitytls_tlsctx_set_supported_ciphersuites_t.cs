// namespace: (global)
// kind: class
// source: dump.cs lines 208408-208426

public sealed class UnityTls.unitytls_interface_struct.unitytls_tlsctx_set_supported_ciphersuites_t : MulticastDelegate // TypeDefIndex: 2492
{
	// Methods

	// RVA: 0x1D01548 Offset: 0x1D01548 VA: 0x1D01548
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D01558 Offset: 0x1D01558 VA: 0x1D01558 Slot: 12
	public virtual void Invoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_ciphersuite* supportedCiphersuites, IntPtr supportedCiphersuitesLen, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D017FC Offset: 0x1D017FC VA: 0x1D017FC Slot: 13
	public virtual IAsyncResult BeginInvoke(UnityTls.unitytls_tlsctx* ctx, UnityTls.unitytls_ciphersuite* supportedCiphersuites, IntPtr supportedCiphersuitesLen, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D018A4 Offset: 0x1D018A4 VA: 0x1D018A4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA2BBC Offset: 0xDA2BBC VA: 0xDA2BBC
