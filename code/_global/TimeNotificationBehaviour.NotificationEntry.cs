// namespace: (global)
// kind: struct
// source: dump.cs lines 351839-351866

private struct TimeNotificationBehaviour.NotificationEntry // TypeDefIndex: 6010
{
	// Fields
	public double time; // 0x0
	public INotification payload; // 0x8
	public bool notificationFired; // 0x10
	public NotificationFlags flags; // 0x12

	// Properties
	public bool triggerInEditor { get; }
	public bool prewarm { get; }
	public bool triggerOnce { get; }

	// Methods

	// RVA: 0xF474B8 Offset: 0xF474B8 VA: 0xF474B8
	public bool get_triggerInEditor() { }

	// RVA: 0xF474C4 Offset: 0xF474C4 VA: 0xF474C4
	public bool get_prewarm() { }

	// RVA: 0xF474D0 Offset: 0xF474D0 VA: 0xF474D0
	public bool get_triggerOnce() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE029CC Offset: 0xE029CC VA: 0xE029CC
[Serializable]
