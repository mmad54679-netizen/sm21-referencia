// namespace: UTNotifications
// kind: class
// source: dump.cs lines 548970-548996

public class LocalNotification : Notification // TypeDefIndex: 10867
{
	// Methods

	// RVA: 0x185B878 Offset: 0x185B878 VA: 0x185B878
	public void .ctor(string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons) { }

	// RVA: 0x185B950 Offset: 0x185B950 VA: 0x185B950
	public void .ctor(string title, string text, int id) { }

	// RVA: 0x185B9E0 Offset: 0x185B9E0 VA: 0x185B9E0
	public void .ctor(JSONNode json) { }

	// RVA: 0x185BBF4 Offset: 0x185BBF4 VA: 0x185BBF4
	public LocalNotification SetUserData(IDictionary<string, string> userData) { }

	// RVA: 0x185BC04 Offset: 0x185BC04 VA: 0x185BC04
	public LocalNotification SetNotificationProfile(string notificationProfile) { }

	// RVA: 0x185BC14 Offset: 0x185BC14 VA: 0x185BC14
	public LocalNotification SetBadgeNumber(int badgeNumber) { }

	// RVA: 0x185BC24 Offset: 0x185BC24 VA: 0x185BC24
	public LocalNotification SetButtons(ICollection<Button> buttons) { }
}

// Namespace: UTNotifications
