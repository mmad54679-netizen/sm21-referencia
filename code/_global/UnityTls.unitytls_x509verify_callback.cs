// namespace: (global)
// kind: class
// source: dump.cs lines 207807-207824

public sealed class UnityTls.unitytls_x509verify_callback : MulticastDelegate // TypeDefIndex: 2458
{
	// Methods

	// RVA: 0x1D04A78 Offset: 0x1D04A78 VA: 0x1D04A78
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D04A88 Offset: 0x1D04A88 VA: 0x1D04A88 Slot: 12
	public virtual UnityTls.unitytls_x509verify_result Invoke(void* userData, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_x509verify_result result, UnityTls.unitytls_errorstate* errorState) { }

	// RVA: 0x1D04D34 Offset: 0x1D04D34 VA: 0x1D04D34 Slot: 13
	public virtual IAsyncResult BeginInvoke(void* userData, UnityTls.unitytls_x509_ref cert, UnityTls.unitytls_x509verify_result result, UnityTls.unitytls_errorstate* errorState, AsyncCallback callback, object object) { }

	// RVA: 0x1D04DF4 Offset: 0x1D04DF4 VA: 0x1D04DF4 Slot: 14
	public virtual UnityTls.unitytls_x509verify_result EndInvoke(IAsyncResult result) { }
}

// Namespace: 
