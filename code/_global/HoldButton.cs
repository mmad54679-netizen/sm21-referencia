// namespace: (global)
// kind: class
// source: dump.cs lines 441316-441378

public class HoldButton : Selectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler // TypeDefIndex: 8416
{
	// Fields
	[SerializeField] // RVA: 0xE3DA70 Offset: 0xE3DA70 VA: 0xE3DA70
	private float _upperLimit; // 0xF8
	[SerializeField] // RVA: 0xE3DA80 Offset: 0xE3DA80 VA: 0xE3DA80
	private float _lowerLimit; // 0xFC
	private float _limitTimercounter; // 0x100
	private float _limitTimer; // 0x104
	[SerializeField] // RVA: 0xE3DA90 Offset: 0xE3DA90 VA: 0xE3DA90
	private UnityEvent _onButtonHeld; // 0x108
	private bool _isButtonHeld; // 0x110

	// Properties
	private bool isButtonHeld { get; set; }
	public UnityEvent OnButtonHeld { get; set; }
	public float upperLimit { get; set; }
	public float lowerLimit { get; set; }

	// Methods

	// RVA: 0x13FB5DC Offset: 0x13FB5DC VA: 0x13FB5DC
	private bool get_isButtonHeld() { }

	// RVA: 0x13FB5E4 Offset: 0x13FB5E4 VA: 0x13FB5E4
	private void set_isButtonHeld(bool value) { }

	// RVA: 0x13FB5FC Offset: 0x13FB5FC VA: 0x13FB5FC
	public UnityEvent get_OnButtonHeld() { }

	// RVA: 0x13FB604 Offset: 0x13FB604 VA: 0x13FB604
	public void set_OnButtonHeld(UnityEvent value) { }

	// RVA: 0x13FB60C Offset: 0x13FB60C VA: 0x13FB60C
	public float get_upperLimit() { }

	// RVA: 0x13FB614 Offset: 0x13FB614 VA: 0x13FB614
	public void set_upperLimit(float value) { }

	// RVA: 0x13FB61C Offset: 0x13FB61C VA: 0x13FB61C
	public float get_lowerLimit() { }

	// RVA: 0x13FB624 Offset: 0x13FB624 VA: 0x13FB624
	public void set_lowerLimit(float value) { }

	// RVA: 0x13FB62C Offset: 0x13FB62C VA: 0x13FB62C Slot: 6
	protected override void Start() { }

	// RVA: 0x13FB65C Offset: 0x13FB65C VA: 0x13FB65C
	private void Update() { }

	// RVA: 0x13FB738 Offset: 0x13FB738 VA: 0x13FB738 Slot: 32
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x13FB754 Offset: 0x13FB754 VA: 0x13FB754 Slot: 33
	public override void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x13FB76C Offset: 0x13FB76C VA: 0x13FB76C
	public void .ctor() { }
}

// Namespace: 
[RequireComponent] // RVA: 0xE37A08 Offset: 0xE37A08 VA: 0xE37A08
