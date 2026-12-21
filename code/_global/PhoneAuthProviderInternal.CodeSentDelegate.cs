// namespace: (global)
// kind: class
// source: dump.cs lines 363482-363499

public sealed class PhoneAuthProviderInternal.CodeSentDelegate : MulticastDelegate // TypeDefIndex: 6364
{
	// Methods

	// RVA: 0x2560420 Offset: 0x2560420 VA: 0x2560420
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2561B34 Offset: 0x2561B34 VA: 0x2561B34 Slot: 12
	public virtual void Invoke(int callbackId, string verificationId, IntPtr token) { }

	// RVA: 0x2561DCC Offset: 0x2561DCC VA: 0x2561DCC Slot: 13
	public virtual IAsyncResult BeginInvoke(int callbackId, string verificationId, IntPtr token, AsyncCallback callback, object object) { }

	// RVA: 0x2561E80 Offset: 0x2561E80 VA: 0x2561E80 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
