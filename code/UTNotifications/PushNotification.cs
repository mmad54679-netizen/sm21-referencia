// namespace: UTNotifications
// kind: class
// source: dump.cs lines 548997-549029

public class PushNotification : Notification // TypeDefIndex: 10868
{
	// Fields
	public readonly PushNotificationsProvider provider; // 0x48

	// Methods

	// RVA: 0x1865CF4 Offset: 0x1865CF4 VA: 0x1865CF4
	public void .ctor(PushNotificationsProvider provider, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons) { }

	// RVA: 0x1865D70 Offset: 0x1865D70 VA: 0x1865D70
	public void .ctor(PushNotificationsProvider provider, string title, string text, int id) { }

	// RVA: 0x1865068 Offset: 0x1865068 VA: 0x1865068
	public void .ctor(JSONNode json) { }

	// RVA: 0x1865DC8 Offset: 0x1865DC8 VA: 0x1865DC8 Slot: 4
	public override JSONClass ToJson() { }

	// RVA: 0x1865EA8 Offset: 0x1865EA8 VA: 0x1865EA8
	public PushNotification SetUserData(IDictionary<string, string> userData) { }

	// RVA: 0x1865EB0 Offset: 0x1865EB0 VA: 0x1865EB0
	public PushNotification SetNotificationProfile(string notificationProfile) { }

	// RVA: 0x1865EB8 Offset: 0x1865EB8 VA: 0x1865EB8
	public PushNotification SetBadgeNumber(int badgeNumber) { }

	// RVA: 0x1865EC0 Offset: 0x1865EC0 VA: 0x1865EC0
	public PushNotification SetButtons(ICollection<Button> buttons) { }
}

// Namespace: UTNotifications
