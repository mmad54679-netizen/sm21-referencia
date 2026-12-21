// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 301985-302173

public class Slider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement // TypeDefIndex: 4806
{
	// Fields
	[SerializeField] // RVA: 0xDEB774 Offset: 0xDEB774 VA: 0xDEB774
	private RectTransform m_FillRect; // 0xF8
	[SerializeField] // RVA: 0xDEB784 Offset: 0xDEB784 VA: 0xDEB784
	private RectTransform m_HandleRect; // 0x100
	[SpaceAttribute] // RVA: 0xDEB794 Offset: 0xDEB794 VA: 0xDEB794
	[SerializeField] // RVA: 0xDEB794 Offset: 0xDEB794 VA: 0xDEB794
	private Slider.Direction m_Direction; // 0x108
	[SerializeField] // RVA: 0xDEB7CC Offset: 0xDEB7CC VA: 0xDEB7CC
	private float m_MinValue; // 0x10C
	[SerializeField] // RVA: 0xDEB7DC Offset: 0xDEB7DC VA: 0xDEB7DC
	private float m_MaxValue; // 0x110
	[SerializeField] // RVA: 0xDEB7EC Offset: 0xDEB7EC VA: 0xDEB7EC
	private bool m_WholeNumbers; // 0x114
	[SerializeField] // RVA: 0xDEB7FC Offset: 0xDEB7FC VA: 0xDEB7FC
	protected float m_Value; // 0x118
	[SpaceAttribute] // RVA: 0xDEB80C Offset: 0xDEB80C VA: 0xDEB80C
	[SerializeField] // RVA: 0xDEB80C Offset: 0xDEB80C VA: 0xDEB80C
	private Slider.SliderEvent m_OnValueChanged; // 0x120
	private Image m_FillImage; // 0x128
	private Transform m_FillTransform; // 0x130
	private RectTransform m_FillContainerRect; // 0x138
	private Transform m_HandleTransform; // 0x140
	private RectTransform m_HandleContainerRect; // 0x148
	private Vector2 m_Offset; // 0x150
	private DrivenRectTransformTracker m_Tracker; // 0x158
	private bool m_DelayedUpdateVisuals; // 0x159

	// Properties
	public RectTransform fillRect { get; set; }
	public RectTransform handleRect { get; set; }
	public Slider.Direction direction { get; set; }
	public float minValue { get; set; }
	public float maxValue { get; set; }
	public bool wholeNumbers { get; set; }
	public virtual float value { get; set; }
	public float normalizedValue { get; set; }
	public Slider.SliderEvent onValueChanged { get; set; }
	private float stepSize { get; }
	private Slider.Axis axis { get; }
	private bool reverseValue { get; }

	// Methods

	// RVA: 0x2172F88 Offset: 0x2172F88 VA: 0x2172F88
	public RectTransform get_fillRect() { }

	// RVA: 0x2172F90 Offset: 0x2172F90 VA: 0x2172F90
	public void set_fillRect(RectTransform value) { }

	// RVA: 0x2173594 Offset: 0x2173594 VA: 0x2173594
	public RectTransform get_handleRect() { }

	// RVA: 0x217359C Offset: 0x217359C VA: 0x217359C
	public void set_handleRect(RectTransform value) { }

	// RVA: 0x2173620 Offset: 0x2173620 VA: 0x2173620
	public Slider.Direction get_direction() { }

	// RVA: 0x2173628 Offset: 0x2173628 VA: 0x2173628
	public void set_direction(Slider.Direction value) { }

	// RVA: 0x21736A4 Offset: 0x21736A4 VA: 0x21736A4
	public float get_minValue() { }

	// RVA: 0x21736AC Offset: 0x21736AC VA: 0x21736AC
	public void set_minValue(float value) { }

	// RVA: 0x2173744 Offset: 0x2173744 VA: 0x2173744
	public float get_maxValue() { }

	// RVA: 0x217374C Offset: 0x217374C VA: 0x217374C
	public void set_maxValue(float value) { }

	// RVA: 0x21737E4 Offset: 0x21737E4 VA: 0x21737E4
	public bool get_wholeNumbers() { }

	// RVA: 0x21737EC Offset: 0x21737EC VA: 0x21737EC
	public void set_wholeNumbers(bool value) { }

	// RVA: 0x2173884 Offset: 0x2173884 VA: 0x2173884 Slot: 46
	public virtual float get_value() { }

	// RVA: 0x2173970 Offset: 0x2173970 VA: 0x2173970 Slot: 47
	public virtual void set_value(float value) { }

	// RVA: 0x2173984 Offset: 0x2173984 VA: 0x2173984 Slot: 48
	public virtual void SetValueWithoutNotify(float input) { }

	// RVA: 0x2173998 Offset: 0x2173998 VA: 0x2173998
	public float get_normalizedValue() { }

	// RVA: 0x2173A84 Offset: 0x2173A84 VA: 0x2173A84
	public void set_normalizedValue(float value) { }

	// RVA: 0x2173B24 Offset: 0x2173B24 VA: 0x2173B24
	public Slider.SliderEvent get_onValueChanged() { }

	// RVA: 0x2173B2C Offset: 0x2173B2C VA: 0x2173B2C
	public void set_onValueChanged(Slider.SliderEvent value) { }

	// RVA: 0x2173B34 Offset: 0x2173B34 VA: 0x2173B34
	private float get_stepSize() { }

	// RVA: 0x2173B60 Offset: 0x2173B60 VA: 0x2173B60
	protected void .ctor() { }

	// RVA: 0x2173C1C Offset: 0x2173C1C VA: 0x2173C1C Slot: 49
	public virtual void Rebuild(CanvasUpdate executing) { }

	// RVA: 0x2173C20 Offset: 0x2173C20 VA: 0x2173C20 Slot: 50
	public virtual void LayoutComplete() { }

	// RVA: 0x2173C24 Offset: 0x2173C24 VA: 0x2173C24 Slot: 51
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x2173C28 Offset: 0x2173C28 VA: 0x2173C28 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2173C70 Offset: 0x2173C70 VA: 0x2173C70 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2173C9C Offset: 0x2173C9C VA: 0x2173C9C Slot: 52
	protected virtual void Update() { }

	// RVA: 0x2173CE4 Offset: 0x2173CE4 VA: 0x2173CE4 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x2173014 Offset: 0x2173014 VA: 0x2173014
	private void UpdateCachedReferences() { }

	// RVA: 0x2173F18 Offset: 0x2173F18 VA: 0x2173F18
	private float ClampValue(float input) { }

	// RVA: 0x2174068 Offset: 0x2174068 VA: 0x2174068 Slot: 53
	protected virtual void Set(float input, bool sendCallback = True) { }

	// RVA: 0x2174134 Offset: 0x2174134 VA: 0x2174134 Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x2174058 Offset: 0x2174058 VA: 0x2174058
	private Slider.Axis get_axis() { }

	// RVA: 0x2174044 Offset: 0x2174044 VA: 0x2174044
	private bool get_reverseValue() { }

	// RVA: 0x21732D4 Offset: 0x21732D4 VA: 0x21732D4
	private void UpdateVisuals() { }

	// RVA: 0x217417C Offset: 0x217417C VA: 0x217417C
	private void UpdateDrag(PointerEventData eventData, Camera cam) { }

	// RVA: 0x2174420 Offset: 0x2174420 VA: 0x2174420
	private bool MayDrag(PointerEventData eventData) { }

	// RVA: 0x2174488 Offset: 0x2174488 VA: 0x2174488 Slot: 32
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x217464C Offset: 0x217464C VA: 0x217464C Slot: 54
	public virtual void OnDrag(PointerEventData eventData) { }

	// RVA: 0x21746A0 Offset: 0x21746A0 VA: 0x21746A0 Slot: 31
	public override void OnMove(AxisEventData eventData) { }

	// RVA: 0x2174918 Offset: 0x2174918 VA: 0x2174918 Slot: 27
	public override Selectable FindSelectableOnLeft() { }

	// RVA: 0x217493C Offset: 0x217493C VA: 0x217493C Slot: 28
	public override Selectable FindSelectableOnRight() { }

	// RVA: 0x2174960 Offset: 0x2174960 VA: 0x2174960 Slot: 29
	public override Selectable FindSelectableOnUp() { }

	// RVA: 0x2174984 Offset: 0x2174984 VA: 0x2174984 Slot: 30
	public override Selectable FindSelectableOnDown() { }

	// RVA: 0x21749A8 Offset: 0x21749A8 VA: 0x21749A8 Slot: 55
	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	// RVA: 0x21749C0 Offset: 0x21749C0 VA: 0x21749C0
	public void SetDirection(Slider.Direction direction, bool includeRectLayouts) { }

	// RVA: 0x2174B54 Offset: 0x2174B54 VA: 0x2174B54 Slot: 42
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: 
