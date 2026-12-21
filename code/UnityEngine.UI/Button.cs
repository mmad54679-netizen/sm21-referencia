// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 296757-296793

public class Button : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler // TypeDefIndex: 4703
{
	// Fields
	[FormerlySerializedAsAttribute] // RVA: 0xDEA010 Offset: 0xDEA010 VA: 0xDEA010
	[SerializeField] // RVA: 0xDEA010 Offset: 0xDEA010 VA: 0xDEA010
	private Button.ButtonClickedEvent m_OnClick; // 0xF8

	// Properties
	public Button.ButtonClickedEvent onClick { get; set; }

	// Methods

	// RVA: 0x1A69390 Offset: 0x1A69390 VA: 0x1A69390
	protected void .ctor() { }

	// RVA: 0x1A69420 Offset: 0x1A69420 VA: 0x1A69420
	public Button.ButtonClickedEvent get_onClick() { }

	// RVA: 0x1A69428 Offset: 0x1A69428 VA: 0x1A69428
	public void set_onClick(Button.ButtonClickedEvent value) { }

	// RVA: 0x1A69430 Offset: 0x1A69430 VA: 0x1A69430
	private void Press() { }

	// RVA: 0x1A694D0 Offset: 0x1A694D0 VA: 0x1A694D0 Slot: 41
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x1A694F0 Offset: 0x1A694F0 VA: 0x1A694F0 Slot: 42
	public virtual void OnSubmit(BaseEventData eventData) { }

	[IteratorStateMachineAttribute] // RVA: 0xDEBD4C Offset: 0xDEBD4C VA: 0xDEBD4C
	// RVA: 0x1A69578 Offset: 0x1A69578 VA: 0x1A69578
	private IEnumerator OnFinishSubmit() { }
}

// Namespace: 
[Serializable]
