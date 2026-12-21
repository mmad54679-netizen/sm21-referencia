// namespace: (global)
// kind: class
// source: dump.cs lines 363464-363481

public sealed class PhoneAuthProviderInternal.VerificationFailedDelegate : MulticastDelegate // TypeDefIndex: 6363
{
	// Methods

	// RVA: 0x2560410 Offset: 0x2560410 VA: 0x2560410
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x25624E0 Offset: 0x25624E0 VA: 0x25624E0 Slot: 12
	public virtual void Invoke(int callbackId, string error) { }

	// RVA: 0x256275C Offset: 0x256275C VA: 0x256275C Slot: 13
	public virtual IAsyncResult BeginInvoke(int callbackId, string error, AsyncCallback callback, object object) { }

	// RVA: 0x25627F4 Offset: 0x25627F4 VA: 0x25627F4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
