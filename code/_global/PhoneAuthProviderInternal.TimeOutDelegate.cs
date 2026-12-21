// namespace: (global)
// kind: class
// source: dump.cs lines 363500-363517

public sealed class PhoneAuthProviderInternal.TimeOutDelegate : MulticastDelegate // TypeDefIndex: 6365
{
	// Methods

	// RVA: 0x2560430 Offset: 0x2560430 VA: 0x2560430
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2561E8C Offset: 0x2561E8C VA: 0x2561E8C Slot: 12
	public virtual void Invoke(int callbackId, string verificationId) { }

	// RVA: 0x2562108 Offset: 0x2562108 VA: 0x2562108 Slot: 13
	public virtual IAsyncResult BeginInvoke(int callbackId, string verificationId, AsyncCallback callback, object object) { }

	// RVA: 0x25621A0 Offset: 0x25621A0 VA: 0x25621A0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: Firebase.Auth
