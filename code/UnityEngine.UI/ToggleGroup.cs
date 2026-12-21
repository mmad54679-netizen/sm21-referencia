// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 302603-302654

public class ToggleGroup : UIBehaviour // TypeDefIndex: 4817
{
	// Fields
	[SerializeField] // RVA: 0xDEB96C Offset: 0xDEB96C VA: 0xDEB96C
	private bool m_AllowSwitchOff; // 0x18
	protected List<Toggle> m_Toggles; // 0x20

	// Properties
	public bool allowSwitchOff { get; set; }

	// Methods

	// RVA: 0x2B63E64 Offset: 0x2B63E64 VA: 0x2B63E64
	public bool get_allowSwitchOff() { }

	// RVA: 0x2B63E6C Offset: 0x2B63E6C VA: 0x2B63E6C
	public void set_allowSwitchOff(bool value) { }

	// RVA: 0x2B63E78 Offset: 0x2B63E78 VA: 0x2B63E78
	protected void .ctor() { }

	// RVA: 0x2B63EE8 Offset: 0x2B63EE8 VA: 0x2B63EE8 Slot: 6
	protected override void Start() { }

	// RVA: 0x2B63F10 Offset: 0x2B63F10 VA: 0x2B63F10
	private void ValidateToggleIsInGroup(Toggle toggle) { }

	// RVA: 0x2B63B50 Offset: 0x2B63B50 VA: 0x2B63B50
	public void NotifyToggleOn(Toggle toggle, bool sendCallback = True) { }

	// RVA: 0x2B63A20 Offset: 0x2B63A20 VA: 0x2B63A20
	public void UnregisterToggle(Toggle toggle) { }

	// RVA: 0x2B63AB8 Offset: 0x2B63AB8 VA: 0x2B63AB8
	public void RegisterToggle(Toggle toggle) { }

	// RVA: 0x2B63690 Offset: 0x2B63690 VA: 0x2B63690
	public void EnsureValidState() { }

	// RVA: 0x2B63C9C Offset: 0x2B63C9C VA: 0x2B63C9C
	public bool AnyTogglesOn() { }

	// RVA: 0x2B64064 Offset: 0x2B64064 VA: 0x2B64064
	public IEnumerable<Toggle> ActiveToggles() { }

	// RVA: 0x2B64154 Offset: 0x2B64154 VA: 0x2B64154
	public void SetAllTogglesOff(bool sendCallback = True) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDE9E28 Offset: 0xDE9E28 VA: 0xDE9E28
[Serializable]
