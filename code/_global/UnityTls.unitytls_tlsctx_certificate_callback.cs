// namespace: (global)
// kind: class
// source: dump.cs lines 207918-207936

public sealed class UnityTls.unitytls_tlsctx_certificate_callback : MulticastDelegate // TypeDefIndex: 2467
{
	// Methods

	// RVA: 0x1D03870 Offset: 0x1D03870 VA: 0x1D03870
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D03880 Offset: 0x1D03880 VA: 0x1D03880 Slot: 12
	public virtual void Invoke(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D03B90 Offset: 0x1D03B90 VA: 0x1D03B90 Slot: 13
	public virtual IAsyncResult BeginInvoke(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D03C70 Offset: 0x1D03C70 VA: 0x1D03C70 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA29F0 Offset: 0xDA29F0 VA: 0xDA29F0
