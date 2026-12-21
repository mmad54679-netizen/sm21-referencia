// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 302499-302581

public class Toggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement // TypeDefIndex: 4814
{
	// Fields
	public Toggle.ToggleTransition toggleTransition; // 0xF8
	public Graphic graphic; // 0x100
	[SerializeField] // RVA: 0xDEB910 Offset: 0xDEB910 VA: 0xDEB910
	private ToggleGroup m_Group; // 0x108
	public Toggle.ToggleEvent onValueChanged; // 0x110
	[TooltipAttribute] // RVA: 0xDEB920 Offset: 0xDEB920 VA: 0xDEB920
	[SerializeField] // RVA: 0xDEB920 Offset: 0xDEB920 VA: 0xDEB920
	private bool m_IsOn; // 0x118

	// Properties
	public ToggleGroup group { get; set; }
	public bool isOn { get; set; }

	// Methods

	// RVA: 0x2B632A8 Offset: 0x2B632A8 VA: 0x2B632A8
	public ToggleGroup get_group() { }

	// RVA: 0x2B632B0 Offset: 0x2B632B0 VA: 0x2B632B0
	public void set_group(ToggleGroup value) { }

	// RVA: 0x2B63518 Offset: 0x2B63518 VA: 0x2B63518
	protected void .ctor() { }

	// RVA: 0x2B635F4 Offset: 0x2B635F4 VA: 0x2B635F4 Slot: 46
	public virtual void Rebuild(CanvasUpdate executing) { }

	// RVA: 0x2B635F8 Offset: 0x2B635F8 VA: 0x2B635F8 Slot: 47
	public virtual void LayoutComplete() { }

	// RVA: 0x2B635FC Offset: 0x2B635FC VA: 0x2B635FC Slot: 48
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x2B63600 Offset: 0x2B63600 VA: 0x2B63600 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2B63744 Offset: 0x2B63744 VA: 0x2B63744 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2B63780 Offset: 0x2B63780 VA: 0x2B63780 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2B637B0 Offset: 0x2B637B0 VA: 0x2B637B0 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x2B632DC Offset: 0x2B632DC VA: 0x2B632DC
	private void SetToggleGroup(ToggleGroup newGroup, bool setMemberValue) { }

	// RVA: 0x2B63C7C Offset: 0x2B63C7C VA: 0x2B63C7C
	public bool get_isOn() { }

	// RVA: 0x2B63C84 Offset: 0x2B63C84 VA: 0x2B63C84
	public void set_isOn(bool value) { }

	// RVA: 0x2B63C90 Offset: 0x2B63C90 VA: 0x2B63C90
	public void SetIsOnWithoutNotify(bool value) { }

	// RVA: 0x2B638BC Offset: 0x2B638BC VA: 0x2B638BC
	private void Set(bool value, bool sendCallback = True) { }

	// RVA: 0x2B63444 Offset: 0x2B63444 VA: 0x2B63444
	private void PlayEffect(bool instant) { }

	// RVA: 0x2B63DCC Offset: 0x2B63DCC VA: 0x2B63DCC Slot: 6
	protected override void Start() { }

	// RVA: 0x2B63DD4 Offset: 0x2B63DD4 VA: 0x2B63DD4
	private void InternalToggle() { }

	// RVA: 0x2B63E38 Offset: 0x2B63E38 VA: 0x2B63E38 Slot: 49
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x2B63E58 Offset: 0x2B63E58 VA: 0x2B63E58 Slot: 50
	public virtual void OnSubmit(BaseEventData eventData) { }

	// RVA: 0x2B63E5C Offset: 0x2B63E5C VA: 0x2B63E5C Slot: 42
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: 
