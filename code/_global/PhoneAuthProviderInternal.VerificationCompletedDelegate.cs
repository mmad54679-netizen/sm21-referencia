// namespace: (global)
// kind: class
// source: dump.cs lines 363446-363463

public sealed class PhoneAuthProviderInternal.VerificationCompletedDelegate : MulticastDelegate // TypeDefIndex: 6362
{
	// Methods

	// RVA: 0x2560400 Offset: 0x2560400 VA: 0x2560400
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x25621AC Offset: 0x25621AC VA: 0x25621AC Slot: 12
	public virtual void Invoke(int callbackId, IntPtr credential) { }

	// RVA: 0x2562428 Offset: 0x2562428 VA: 0x2562428 Slot: 13
	public virtual IAsyncResult BeginInvoke(int callbackId, IntPtr credential, AsyncCallback callback, object object) { }

	// RVA: 0x25624D4 Offset: 0x25624D4 VA: 0x25624D4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
