// namespace: (global)
// kind: class
// source: dump.cs lines 441575-441610

public class ToggleButton : ToggleSelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler // TypeDefIndex: 8421
{
	// Fields
	[SerializeField] // RVA: 0xE3DB90 Offset: 0xE3DB90 VA: 0xE3DB90
	private ToggleButton.ButtonClickedEvent m_OnClick; // 0x180

	// Properties
	public ToggleButton.ButtonClickedEvent onClick { get; set; }

	// Methods

	// RVA: 0x13A384C Offset: 0x13A384C VA: 0x13A384C
	public ToggleButton.ButtonClickedEvent get_onClick() { }

	// RVA: 0x13A3854 Offset: 0x13A3854 VA: 0x13A3854
	public void set_onClick(ToggleButton.ButtonClickedEvent value) { }

	// RVA: 0x13A385C Offset: 0x13A385C VA: 0x13A385C
	private void Press() { }

	// RVA: 0x13A38F0 Offset: 0x13A38F0 VA: 0x13A38F0 Slot: 41
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x13A3910 Offset: 0x13A3910 VA: 0x13A3910 Slot: 42
	public virtual void OnSubmit(BaseEventData eventData) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4C474 Offset: 0xE4C474 VA: 0xE4C474
	// RVA: 0x13A3998 Offset: 0x13A3998 VA: 0x13A3998
	private IEnumerator OnFinishSubmit() { }

	// RVA: 0x13A3A34 Offset: 0x13A3A34 VA: 0x13A3A34
	public void .ctor() { }
}

// Namespace: 
[Serializable]
