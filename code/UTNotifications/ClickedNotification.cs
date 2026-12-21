// namespace: UTNotifications
// kind: class
// source: dump.cs lines 549163-549184

public class ClickedNotification : ReceivedNotification // TypeDefIndex: 10872
{
	// Fields
	public const int BUTTON_NONE = -1;
	public readonly int clickedButtonIndex; // 0x18

	// Properties
	public override IDictionary<string, string> userData { get; }

	// Methods

	// RVA: 0x18542C0 Offset: 0x18542C0 VA: 0x18542C0
	public void .ctor(Notification notification, int clickedButtonIndex) { }

	// RVA: 0x1854328 Offset: 0x1854328 VA: 0x1854328
	public void .ctor(JSONNode json) { }

	// RVA: 0x185441C Offset: 0x185441C VA: 0x185441C Slot: 4
	public override IDictionary<string, string> get_userData() { }
}

// Namespace: UTNotifications
