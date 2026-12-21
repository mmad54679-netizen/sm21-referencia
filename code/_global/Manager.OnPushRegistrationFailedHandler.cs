// namespace: (global)
// kind: class
// source: dump.cs lines 548769-548786

public sealed class Manager.OnPushRegistrationFailedHandler : MulticastDelegate // TypeDefIndex: 10859
{
	// Methods

	// RVA: 0x185F2E4 Offset: 0x185F2E4 VA: 0x185F2E4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x185DE50 Offset: 0x185DE50 VA: 0x185DE50 Slot: 12
	public virtual void Invoke(string error) { }

	// RVA: 0x185F2F4 Offset: 0x185F2F4 VA: 0x185F2F4 Slot: 13
	public virtual IAsyncResult BeginInvoke(string error, AsyncCallback callback, object object) { }

	// RVA: 0x185F318 Offset: 0x185F318 VA: 0x185F318 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
