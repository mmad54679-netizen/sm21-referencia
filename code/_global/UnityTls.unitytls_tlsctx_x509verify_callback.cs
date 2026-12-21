// namespace: (global)
// kind: class
// source: dump.cs lines 207937-207954

public sealed class UnityTls.unitytls_tlsctx_x509verify_callback : MulticastDelegate // TypeDefIndex: 2468
{
	// Methods

	// RVA: 0x1D04708 Offset: 0x1D04708 VA: 0x1D04708
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D04718 Offset: 0x1D04718 VA: 0x1D04718 Slot: 12
	public virtual UnityTls.unitytls_x509verify_result Invoke(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D049AC Offset: 0x1D049AC VA: 0x1D049AC Slot: 13
	public virtual IAsyncResult BeginInvoke(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D04A4C Offset: 0x1D04A4C VA: 0x1D04A4C Slot: 14
	public virtual UnityTls.unitytls_x509verify_result EndInvoke(IAsyncResult result) { }
}

// Namespace: 
