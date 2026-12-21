// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549108-549162

public class ReceivedNotification // TypeDefIndex: 10871
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48220 Offset: 0xE48220 VA: 0xE48220
	private Notification <notification>k__BackingField; // 0x10

	// Properties
	public Notification notification { get; set; }
	public string title { get; }
	public string text { get; }
	public int id { get; }
	public virtual IDictionary<string, string> userData { get; }
	public string notificationProfile { get; }
	public int badgeNumber { get; }
	public ICollection<Button> buttons { get; }

	// Methods

	// RVA: 0x18542FC Offset: 0x18542FC VA: 0x18542FC
	public void .ctor(Notification notification) { }

	// RVA: 0x18543E8 Offset: 0x18543E8 VA: 0x18543E8
	public void .ctor(JSONNode json) { }

	[CompilerGeneratedAttribute] // RVA: 0xE621E0 Offset: 0xE621E0 VA: 0xE621E0
	// RVA: 0x1865EC8 Offset: 0x1865EC8 VA: 0x1865EC8
	public Notification get_notification() { }

	[CompilerGeneratedAttribute] // RVA: 0xE621F0 Offset: 0xE621F0 VA: 0xE621F0
	// RVA: 0x1865ED0 Offset: 0x1865ED0 VA: 0x1865ED0
	private void set_notification(Notification value) { }

	// RVA: 0x1865B68 Offset: 0x1865B68 VA: 0x1865B68
	public string get_title() { }

	// RVA: 0x1865B84 Offset: 0x1865B84 VA: 0x1865B84
	public string get_text() { }

	// RVA: 0x185F1DC Offset: 0x185F1DC VA: 0x185F1DC
	public int get_id() { }

	// RVA: 0x1854868 Offset: 0x1854868 VA: 0x1854868 Slot: 4
	public virtual IDictionary<string, string> get_userData() { }

	// RVA: 0x1865BA0 Offset: 0x1865BA0 VA: 0x1865BA0
	public string get_notificationProfile() { }

	// RVA: 0x1865C30 Offset: 0x1865C30 VA: 0x1865C30
	public int get_badgeNumber() { }

	// RVA: 0x1865ED8 Offset: 0x1865ED8 VA: 0x1865ED8
	public ICollection<Button> get_buttons() { }
}

// Namespace: UTNotifications
