// namespace: (global)
// kind: class
// source: dump.cs lines 548751-548768

public sealed class Manager.OnSendRegistrationIdHandler : MulticastDelegate // TypeDefIndex: 10858
{
	// Methods

	// RVA: 0x185F324 Offset: 0x185F324 VA: 0x185F324
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x185DA48 Offset: 0x185DA48 VA: 0x185DA48 Slot: 12
	public virtual void Invoke(string providerName, string registrationId) { }

	// RVA: 0x185F334 Offset: 0x185F334 VA: 0x185F334 Slot: 13
	public virtual IAsyncResult BeginInvoke(string providerName, string registrationId, AsyncCallback callback, object object) { }

	// RVA: 0x185F364 Offset: 0x185F364 VA: 0x185F364 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
