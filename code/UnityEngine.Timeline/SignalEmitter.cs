// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351317-351364

public class SignalEmitter : Marker, INotification, INotificationOptionProvider // TypeDefIndex: 5993
{
	// Fields
	[SerializeField] // RVA: 0xE03754 Offset: 0xE03754 VA: 0xE03754
	private bool m_Retroactive; // 0x28
	[SerializeField] // RVA: 0xE03764 Offset: 0xE03764 VA: 0xE03764
	private bool m_EmitOnce; // 0x29
	[SerializeField] // RVA: 0xE03774 Offset: 0xE03774 VA: 0xE03774
	private SignalAsset m_Asset; // 0x30

	// Properties
	public bool retroactive { get; set; }
	public bool emitOnce { get; set; }
	public SignalAsset asset { get; set; }
	private PropertyName UnityEngine.Playables.INotification.id { get; }
	private NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.flags { get; }

	// Methods

	// RVA: 0x1E514A4 Offset: 0x1E514A4 VA: 0x1E514A4
	public bool get_retroactive() { }

	// RVA: 0x1E514AC Offset: 0x1E514AC VA: 0x1E514AC
	public void set_retroactive(bool value) { }

	// RVA: 0x1E514B8 Offset: 0x1E514B8 VA: 0x1E514B8
	public bool get_emitOnce() { }

	// RVA: 0x1E514C0 Offset: 0x1E514C0 VA: 0x1E514C0
	public void set_emitOnce(bool value) { }

	// RVA: 0x1E514CC Offset: 0x1E514CC VA: 0x1E514CC
	public SignalAsset get_asset() { }

	// RVA: 0x1E514D4 Offset: 0x1E514D4 VA: 0x1E514D4
	public void set_asset(SignalAsset value) { }

	// RVA: 0x1E514DC Offset: 0x1E514DC VA: 0x1E514DC Slot: 9
	private PropertyName UnityEngine.Playables.INotification.get_id() { }

	// RVA: 0x1E515A0 Offset: 0x1E515A0 VA: 0x1E515A0 Slot: 10
	private NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.get_flags() { }

	// RVA: 0x1E515C8 Offset: 0x1E515C8 VA: 0x1E515C8
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline
