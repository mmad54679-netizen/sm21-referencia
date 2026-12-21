// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549069-549107

public class ScheduledRepeatingNotification : ScheduledNotification // TypeDefIndex: 10870
{
	// Fields
	public readonly int intervalSeconds; // 0x50

	// Properties
	public override bool IsRepeating { get; }

	// Methods

	// RVA: 0x185D044 Offset: 0x185D044 VA: 0x185D044
	public void .ctor(DateTime triggerDateTime, int intervalSeconds, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons) { }

	// RVA: 0x1866C30 Offset: 0x1866C30 VA: 0x1866C30
	public void .ctor(DateTime triggerDateTime, int intervalSeconds, string title, string text, int id) { }

	// RVA: 0x186519C Offset: 0x186519C VA: 0x186519C
	public void .ctor(JSONNode json) { }

	// RVA: 0x1866C90 Offset: 0x1866C90 VA: 0x1866C90 Slot: 4
	public override JSONClass ToJson() { }

	// RVA: 0x1866D4C Offset: 0x1866D4C VA: 0x1866D4C
	public ScheduledRepeatingNotification SetUserData(IDictionary<string, string> userData) { }

	// RVA: 0x1866D54 Offset: 0x1866D54 VA: 0x1866D54
	public ScheduledRepeatingNotification SetNotificationProfile(string notificationProfile) { }

	// RVA: 0x1866D5C Offset: 0x1866D5C VA: 0x1866D5C
	public ScheduledRepeatingNotification SetBadgeNumber(int badgeNumber) { }

	// RVA: 0x1866D64 Offset: 0x1866D64 VA: 0x1866D64
	public ScheduledRepeatingNotification SetButtons(ICollection<Button> buttons) { }

	// RVA: 0x1866D6C Offset: 0x1866D6C VA: 0x1866D6C Slot: 5
	public override bool get_IsRepeating() { }
}

// Namespace: UTNotifications
