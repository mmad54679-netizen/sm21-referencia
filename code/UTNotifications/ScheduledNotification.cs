// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549030-549068

public class ScheduledNotification : LocalNotification // TypeDefIndex: 10869
{
	// Fields
	public readonly DateTime triggerDateTime; // 0x48

	// Properties
	public virtual bool IsRepeating { get; }

	// Methods

	// RVA: 0x185CC2C Offset: 0x185CC2C VA: 0x185CC2C
	public void .ctor(DateTime triggerDateTime, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons) { }

	// RVA: 0x18665FC Offset: 0x18665FC VA: 0x18665FC
	public void .ctor(DateTime triggerDateTime, string title, string text, int id) { }

	// RVA: 0x1865230 Offset: 0x1865230 VA: 0x1865230
	public void .ctor(JSONNode json) { }

	// RVA: 0x1866654 Offset: 0x1866654 VA: 0x1866654 Slot: 4
	public override JSONClass ToJson() { }

	// RVA: 0x1866710 Offset: 0x1866710 VA: 0x1866710
	public ScheduledNotification SetUserData(IDictionary<string, string> userData) { }

	// RVA: 0x1866718 Offset: 0x1866718 VA: 0x1866718
	public ScheduledNotification SetNotificationProfile(string notificationProfile) { }

	// RVA: 0x1866720 Offset: 0x1866720 VA: 0x1866720
	public ScheduledNotification SetBadgeNumber(int badgeNumber) { }

	// RVA: 0x1866728 Offset: 0x1866728 VA: 0x1866728
	public ScheduledNotification SetButtons(ICollection<Button> buttons) { }

	// RVA: 0x1866730 Offset: 0x1866730 VA: 0x1866730 Slot: 5
	public virtual bool get_IsRepeating() { }
}

// Namespace: UTNotifications
