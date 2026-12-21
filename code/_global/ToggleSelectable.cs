// namespace: (global)
// kind: class
// source: dump.cs lines 441661-441740

public class ToggleSelectable : Selectable // TypeDefIndex: 8424
{
	// Fields
	[SerializeField] // RVA: 0xE3DBA0 Offset: 0xE3DBA0 VA: 0xE3DBA0
	private bool _isToggled; // 0xF8
	[SerializeField] // RVA: 0xE3DBB0 Offset: 0xE3DBB0 VA: 0xE3DBB0
	private ColorBlock _toggledColors; // 0xFC
	[SerializeField] // RVA: 0xE3DBC0 Offset: 0xE3DBC0 VA: 0xE3DBC0
	private SpriteState _toggledSpriteState; // 0x158
	[SerializeField] // RVA: 0xE3DBD0 Offset: 0xE3DBD0 VA: 0xE3DBD0
	private AnimationTriggers _toggledAnimationTriggers; // 0x178

	// Properties
	public bool isToggled { get; set; }
	public ColorBlock toggledColors { get; set; }
	public SpriteState toggledSpriteState { get; set; }
	public AnimationTriggers toggledAnimationTriggers { get; set; }

	// Methods

	// RVA: 0x13A3CC8 Offset: 0x13A3CC8 VA: 0x13A3CC8
	public bool get_isToggled() { }

	// RVA: 0x13A3CD0 Offset: 0x13A3CD0 VA: 0x13A3CD0
	public void set_isToggled(bool value) { }

	// RVA: 0x13A3D14 Offset: 0x13A3D14 VA: 0x13A3D14
	public ColorBlock get_toggledColors() { }

	// RVA: 0x13A3D24 Offset: 0x13A3D24 VA: 0x13A3D24
	public void set_toggledColors(ColorBlock value) { }

	// RVA: 0x13A3D40 Offset: 0x13A3D40 VA: 0x13A3D40
	public SpriteState get_toggledSpriteState() { }

	// RVA: 0x13A3D58 Offset: 0x13A3D58 VA: 0x13A3D58
	public void set_toggledSpriteState(SpriteState value) { }

	// RVA: 0x13A3D70 Offset: 0x13A3D70 VA: 0x13A3D70
	public AnimationTriggers get_toggledAnimationTriggers() { }

	// RVA: 0x13A3D78 Offset: 0x13A3D78 VA: 0x13A3D78
	public void set_toggledAnimationTriggers(AnimationTriggers value) { }

	// RVA: 0x13A3D80 Offset: 0x13A3D80 VA: 0x13A3D80 Slot: 26
	protected override void DoStateTransition(Selectable.SelectionState state, bool instant) { }

	// RVA: 0x13A3FA4 Offset: 0x13A3FA4 VA: 0x13A3FA4
	private void StartColorTween(Color targetColor, bool instant) { }

	// RVA: 0x13A409C Offset: 0x13A409C VA: 0x13A409C
	private void DoSpriteSwap(Sprite newSprite) { }

	// RVA: 0x13A415C Offset: 0x13A415C VA: 0x13A415C
	private void TriggerAnimation(string triggername) { }

	// RVA: 0x13A4324 Offset: 0x13A4324 VA: 0x13A4324 Slot: 32
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x13A432C Offset: 0x13A432C VA: 0x13A432C Slot: 33
	public override void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x13A4388 Offset: 0x13A4388 VA: 0x13A4388 Slot: 34
	public override void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x13A4390 Offset: 0x13A4390 VA: 0x13A4390 Slot: 35
	public override void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x13A4398 Offset: 0x13A4398 VA: 0x13A4398 Slot: 36
	public override void OnSelect(BaseEventData eventData) { }

	// RVA: 0x13A43A0 Offset: 0x13A43A0 VA: 0x13A43A0 Slot: 37
	public override void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x13A3AE4 Offset: 0x13A3AE4 VA: 0x13A3AE4
	public void .ctor() { }
}

// Namespace: 
[RequireComponent] // RVA: 0xE37AE0 Offset: 0xE37AE0 VA: 0xE37AE0
