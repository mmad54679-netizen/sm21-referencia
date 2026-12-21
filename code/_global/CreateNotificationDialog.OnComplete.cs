// namespace: (global)
// kind: class
// source: dump.cs lines 547740-547758

public sealed class CreateNotificationDialog.OnComplete : MulticastDelegate // TypeDefIndex: 10832
{
	// Methods

	// RVA: 0x1855084 Offset: 0x1855084 VA: 0x1855084
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1854B58 Offset: 0x1854B58 VA: 0x1854B58 Slot: 12
	public virtual void Invoke(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons) { }

	// RVA: 0x1855094 Offset: 0x1855094 VA: 0x1855094 Slot: 13
	public virtual IAsyncResult BeginInvoke(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons, AsyncCallback callback, object object) { }

	// RVA: 0x1855190 Offset: 0x1855190 VA: 0x1855190 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UTNotifications
[RequireComponent] // RVA: 0xE382D8 Offset: 0xE382D8 VA: 0xE382D8
