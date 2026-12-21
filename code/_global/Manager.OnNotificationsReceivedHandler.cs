// namespace: (global)
// kind: class
// source: dump.cs lines 548805-548823

public sealed class Manager.OnNotificationsReceivedHandler : MulticastDelegate // TypeDefIndex: 10861
{
	// Methods

	// RVA: 0x185F2A4 Offset: 0x185F2A4 VA: 0x185F2A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x185E808 Offset: 0x185E808 VA: 0x185E808 Slot: 12
	public virtual void Invoke(IList<ReceivedNotification> receivedNotifications) { }

	// RVA: 0x185F2B4 Offset: 0x185F2B4 VA: 0x185F2B4 Slot: 13
	public virtual IAsyncResult BeginInvoke(IList<ReceivedNotification> receivedNotifications, AsyncCallback callback, object object) { }

	// RVA: 0x185F2D8 Offset: 0x185F2D8 VA: 0x185F2D8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C8F8 Offset: 0xE3C8F8 VA: 0xE3C8F8
