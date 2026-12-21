// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 301394-301567

public class Scrollbar : Selectable, IBeginDragHandler, IEventSystemHandler, IDragHandler, IInitializePotentialDragHandler, ICanvasElement // TypeDefIndex: 4797
{
	// Fields
	[SerializeField] // RVA: 0xDEB3F0 Offset: 0xDEB3F0 VA: 0xDEB3F0
	private RectTransform m_HandleRect; // 0xF8
	[SerializeField] // RVA: 0xDEB400 Offset: 0xDEB400 VA: 0xDEB400
	private Scrollbar.Direction m_Direction; // 0x100
	[RangeAttribute] // RVA: 0xDEB410 Offset: 0xDEB410 VA: 0xDEB410
	[SerializeField] // RVA: 0xDEB410 Offset: 0xDEB410 VA: 0xDEB410
	private float m_Value; // 0x104
	[RangeAttribute] // RVA: 0xDEB450 Offset: 0xDEB450 VA: 0xDEB450
	[SerializeField] // RVA: 0xDEB450 Offset: 0xDEB450 VA: 0xDEB450
	private float m_Size; // 0x108
	[RangeAttribute] // RVA: 0xDEB490 Offset: 0xDEB490 VA: 0xDEB490
	[SerializeField] // RVA: 0xDEB490 Offset: 0xDEB490 VA: 0xDEB490
	private int m_NumberOfSteps; // 0x10C
	[SpaceAttribute] // RVA: 0xDEB4D0 Offset: 0xDEB4D0 VA: 0xDEB4D0
	[SerializeField] // RVA: 0xDEB4D0 Offset: 0xDEB4D0 VA: 0xDEB4D0
	private Scrollbar.ScrollEvent m_OnValueChanged; // 0x110
	private RectTransform m_ContainerRect; // 0x118
	private Vector2 m_Offset; // 0x120
	private DrivenRectTransformTracker m_Tracker; // 0x128
	private Coroutine m_PointerDownRepeat; // 0x130
	private bool isPointerDownAndNotDragging; // 0x138
	private bool m_DelayedUpdateVisuals; // 0x139

	// Properties
	public RectTransform handleRect { get; set; }
	public Scrollbar.Direction direction { get; set; }
	public float value { get; set; }
	public float size { get; set; }
	public int numberOfSteps { get; set; }
	public Scrollbar.ScrollEvent onValueChanged { get; set; }
	private float stepSize { get; }
	private Scrollbar.Axis axis { get; }
	private bool reverseValue { get; }

	// Methods

	// RVA: 0x216EB1C Offset: 0x216EB1C VA: 0x216EB1C
	public RectTransform get_handleRect() { }

	// RVA: 0x216EB24 Offset: 0x216EB24 VA: 0x216EB24
	public void set_handleRect(RectTransform value) { }

	// RVA: 0x216EE78 Offset: 0x216EE78 VA: 0x216EE78
	public Scrollbar.Direction get_direction() { }

	// RVA: 0x216EE80 Offset: 0x216EE80 VA: 0x216EE80
	public void set_direction(Scrollbar.Direction value) { }

	// RVA: 0x216EEFC Offset: 0x216EEFC VA: 0x216EEFC
	protected void .ctor() { }

	// RVA: 0x216F0F4 Offset: 0x216F0F4 VA: 0x216F0F4
	public float get_value() { }

	// RVA: 0x216D468 Offset: 0x216D468 VA: 0x216D468
	public void set_value(float value) { }

	// RVA: 0x216F2CC Offset: 0x216F2CC VA: 0x216F2CC Slot: 47
	public virtual void SetValueWithoutNotify(float input) { }

	// RVA: 0x216F2D4 Offset: 0x216F2D4 VA: 0x216F2D4
	public float get_size() { }

	// RVA: 0x216D270 Offset: 0x216D270 VA: 0x216D270
	public void set_size(float value) { }

	// RVA: 0x216F2DC Offset: 0x216F2DC VA: 0x216F2DC
	public int get_numberOfSteps() { }

	// RVA: 0x216F2E4 Offset: 0x216F2E4 VA: 0x216F2E4
	public void set_numberOfSteps(int value) { }

	// RVA: 0x216F370 Offset: 0x216F370 VA: 0x216F370
	public Scrollbar.ScrollEvent get_onValueChanged() { }

	// RVA: 0x216F378 Offset: 0x216F378 VA: 0x216F378
	public void set_onValueChanged(Scrollbar.ScrollEvent value) { }

	// RVA: 0x216F380 Offset: 0x216F380 VA: 0x216F380
	private float get_stepSize() { }

	// RVA: 0x216F3AC Offset: 0x216F3AC VA: 0x216F3AC Slot: 48
	public virtual void Rebuild(CanvasUpdate executing) { }

	// RVA: 0x216F3B0 Offset: 0x216F3B0 VA: 0x216F3B0 Slot: 49
	public virtual void LayoutComplete() { }

	// RVA: 0x216F3B4 Offset: 0x216F3B4 VA: 0x216F3B4 Slot: 50
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x216F3B8 Offset: 0x216F3B8 VA: 0x216F3B8 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x216F5F4 Offset: 0x216F5F4 VA: 0x216F5F4 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x216F798 Offset: 0x216F798 VA: 0x216F798 Slot: 51
	protected virtual void Update() { }

	// RVA: 0x216EBA8 Offset: 0x216EBA8 VA: 0x216EBA8
	private void UpdateCachedReferences() { }

	// RVA: 0x216F200 Offset: 0x216F200 VA: 0x216F200
	private void Set(float input, bool sendCallback = True) { }

	// RVA: 0x216F7AC Offset: 0x216F7AC VA: 0x216F7AC Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x216F7F4 Offset: 0x216F7F4 VA: 0x216F7F4
	private Scrollbar.Axis get_axis() { }

	// RVA: 0x216F804 Offset: 0x216F804 VA: 0x216F804
	private bool get_reverseValue() { }

	// RVA: 0x216EC9C Offset: 0x216EC9C VA: 0x216EC9C
	private void UpdateVisuals() { }

	// RVA: 0x216F818 Offset: 0x216F818 VA: 0x216F818
	private void UpdateDrag(PointerEventData eventData) { }

	// RVA: 0x216FACC Offset: 0x216FACC VA: 0x216FACC
	private void DoUpdateDrag(Vector2 handleCorner, float remainingSize) { }

	// RVA: 0x216FC10 Offset: 0x216FC10 VA: 0x216FC10
	private bool MayDrag(PointerEventData eventData) { }

	// RVA: 0x216FC78 Offset: 0x216FC78 VA: 0x216FC78 Slot: 52
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x216FE84 Offset: 0x216FE84 VA: 0x216FE84 Slot: 53
	public virtual void OnDrag(PointerEventData eventData) { }

	// RVA: 0x216FF30 Offset: 0x216FF30 VA: 0x216FF30 Slot: 32
	public override void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x217018C Offset: 0x217018C VA: 0x217018C
	protected IEnumerator ClickRepeat(PointerEventData eventData) { }

	[IteratorStateMachineAttribute] // RVA: 0xDED0B4 Offset: 0xDED0B4 VA: 0xDED0B4
	// RVA: 0x21700F8 Offset: 0x21700F8 VA: 0x21700F8
	protected IEnumerator ClickRepeat(Vector2 screenPosition, Camera camera) { }

	// RVA: 0x2170204 Offset: 0x2170204 VA: 0x2170204 Slot: 33
	public override void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x217024C Offset: 0x217024C VA: 0x217024C Slot: 31
	public override void OnMove(AxisEventData eventData) { }

	// RVA: 0x2170578 Offset: 0x2170578 VA: 0x2170578 Slot: 27
	public override Selectable FindSelectableOnLeft() { }

	// RVA: 0x21706DC Offset: 0x21706DC VA: 0x21706DC Slot: 28
	public override Selectable FindSelectableOnRight() { }

	// RVA: 0x2170840 Offset: 0x2170840 VA: 0x2170840 Slot: 29
	public override Selectable FindSelectableOnUp() { }

	// RVA: 0x21709A4 Offset: 0x21709A4 VA: 0x21709A4 Slot: 30
	public override Selectable FindSelectableOnDown() { }

	// RVA: 0x2170B08 Offset: 0x2170B08 VA: 0x2170B08 Slot: 54
	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	// RVA: 0x2170B20 Offset: 0x2170B20 VA: 0x2170B20
	public void SetDirection(Scrollbar.Direction direction, bool includeRectLayouts) { }

	// RVA: 0x2170CB4 Offset: 0x2170CB4 VA: 0x2170CB4 Slot: 43
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: 
