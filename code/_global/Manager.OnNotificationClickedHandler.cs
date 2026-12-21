// namespace: (global)
// kind: class
// source: dump.cs lines 548787-548804

public sealed class Manager.OnNotificationClickedHandler : MulticastDelegate // TypeDefIndex: 10860
{
	// Methods

	// RVA: 0x185F264 Offset: 0x185F264 VA: 0x185F264
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x185E390 Offset: 0x185E390 VA: 0x185E390 Slot: 12
	public virtual void Invoke(ReceivedNotification notification) { }

	// RVA: 0x185F274 Offset: 0x185F274 VA: 0x185F274 Slot: 13
	public virtual IAsyncResult BeginInvoke(ReceivedNotification notification, AsyncCallback callback, object object) { }

	// RVA: 0x185F298 Offset: 0x185F298 VA: 0x185F298 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
