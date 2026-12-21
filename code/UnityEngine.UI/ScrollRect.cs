// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300994-301360

public class ScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController // TypeDefIndex: 4793
{
	// Fields
	[SerializeField] // RVA: 0xDEB2F0 Offset: 0xDEB2F0 VA: 0xDEB2F0
	private RectTransform m_Content; // 0x18
	[SerializeField] // RVA: 0xDEB300 Offset: 0xDEB300 VA: 0xDEB300
	private bool m_Horizontal; // 0x20
	[SerializeField] // RVA: 0xDEB310 Offset: 0xDEB310 VA: 0xDEB310
	private bool m_Vertical; // 0x21
	[SerializeField] // RVA: 0xDEB320 Offset: 0xDEB320 VA: 0xDEB320
	private ScrollRect.MovementType m_MovementType; // 0x24
	[SerializeField] // RVA: 0xDEB330 Offset: 0xDEB330 VA: 0xDEB330
	private float m_Elasticity; // 0x28
	[SerializeField] // RVA: 0xDEB340 Offset: 0xDEB340 VA: 0xDEB340
	private bool m_Inertia; // 0x2C
	[SerializeField] // RVA: 0xDEB350 Offset: 0xDEB350 VA: 0xDEB350
	private float m_DecelerationRate; // 0x30
	[SerializeField] // RVA: 0xDEB360 Offset: 0xDEB360 VA: 0xDEB360
	private float m_ScrollSensitivity; // 0x34
	[SerializeField] // RVA: 0xDEB370 Offset: 0xDEB370 VA: 0xDEB370
	private RectTransform m_Viewport; // 0x38
	[SerializeField] // RVA: 0xDEB380 Offset: 0xDEB380 VA: 0xDEB380
	private Scrollbar m_HorizontalScrollbar; // 0x40
	[SerializeField] // RVA: 0xDEB390 Offset: 0xDEB390 VA: 0xDEB390
	private Scrollbar m_VerticalScrollbar; // 0x48
	[SerializeField] // RVA: 0xDEB3A0 Offset: 0xDEB3A0 VA: 0xDEB3A0
	private ScrollRect.ScrollbarVisibility m_HorizontalScrollbarVisibility; // 0x50
	[SerializeField] // RVA: 0xDEB3B0 Offset: 0xDEB3B0 VA: 0xDEB3B0
	private ScrollRect.ScrollbarVisibility m_VerticalScrollbarVisibility; // 0x54
	[SerializeField] // RVA: 0xDEB3C0 Offset: 0xDEB3C0 VA: 0xDEB3C0
	private float m_HorizontalScrollbarSpacing; // 0x58
	[SerializeField] // RVA: 0xDEB3D0 Offset: 0xDEB3D0 VA: 0xDEB3D0
	private float m_VerticalScrollbarSpacing; // 0x5C
	[SerializeField] // RVA: 0xDEB3E0 Offset: 0xDEB3E0 VA: 0xDEB3E0
	private ScrollRect.ScrollRectEvent m_OnValueChanged; // 0x60
	private Vector2 m_PointerStartLocalCursor; // 0x68
	protected Vector2 m_ContentStartPosition; // 0x70
	private RectTransform m_ViewRect; // 0x78
	protected Bounds m_ContentBounds; // 0x80
	private Bounds m_ViewBounds; // 0x98
	private Vector2 m_Velocity; // 0xB0
	private bool m_Dragging; // 0xB8
	private bool m_Scrolling; // 0xB9
	private Vector2 m_PrevPosition; // 0xBC
	private Bounds m_PrevContentBounds; // 0xC4
	private Bounds m_PrevViewBounds; // 0xDC
	private bool m_HasRebuiltLayout; // 0xF4
	private bool m_HSliderExpand; // 0xF5
	private bool m_VSliderExpand; // 0xF6
	private float m_HSliderHeight; // 0xF8
	private float m_VSliderWidth; // 0xFC
	private RectTransform m_Rect; // 0x100
	private RectTransform m_HorizontalScrollbarRect; // 0x108
	private RectTransform m_VerticalScrollbarRect; // 0x110
	private DrivenRectTransformTracker m_Tracker; // 0x118
	private readonly Vector3[] m_Corners; // 0x120

	// Properties
	public RectTransform content { get; set; }
	public bool horizontal { get; set; }
	public bool vertical { get; set; }
	public ScrollRect.MovementType movementType { get; set; }
	public float elasticity { get; set; }
	public bool inertia { get; set; }
	public float decelerationRate { get; set; }
	public float scrollSensitivity { get; set; }
	public RectTransform viewport { get; set; }
	public Scrollbar horizontalScrollbar { get; set; }
	public Scrollbar verticalScrollbar { get; set; }
	public ScrollRect.ScrollbarVisibility horizontalScrollbarVisibility { get; set; }
	public ScrollRect.ScrollbarVisibility verticalScrollbarVisibility { get; set; }
	public float horizontalScrollbarSpacing { get; set; }
	public float verticalScrollbarSpacing { get; set; }
	public ScrollRect.ScrollRectEvent onValueChanged { get; set; }
	protected RectTransform viewRect { get; }
	public Vector2 velocity { get; set; }
	private RectTransform rectTransform { get; }
	public Vector2 normalizedPosition { get; set; }
	public float horizontalNormalizedPosition { get; set; }
	public float verticalNormalizedPosition { get; set; }
	private bool hScrollingNeeded { get; }
	private bool vScrollingNeeded { get; }
	public virtual float minWidth { get; }
	public virtual float preferredWidth { get; }
	public virtual float flexibleWidth { get; }
	public virtual float minHeight { get; }
	public virtual float preferredHeight { get; }
	public virtual float flexibleHeight { get; }
	public virtual int layoutPriority { get; }

	// Methods

	// RVA: 0x216A858 Offset: 0x216A858 VA: 0x216A858
	public RectTransform get_content() { }

	// RVA: 0x216A860 Offset: 0x216A860 VA: 0x216A860
	public void set_content(RectTransform value) { }

	// RVA: 0x216A868 Offset: 0x216A868 VA: 0x216A868
	public bool get_horizontal() { }

	// RVA: 0x216A870 Offset: 0x216A870 VA: 0x216A870
	public void set_horizontal(bool value) { }

	// RVA: 0x216A87C Offset: 0x216A87C VA: 0x216A87C
	public bool get_vertical() { }

	// RVA: 0x216A884 Offset: 0x216A884 VA: 0x216A884
	public void set_vertical(bool value) { }

	// RVA: 0x216A890 Offset: 0x216A890 VA: 0x216A890
	public ScrollRect.MovementType get_movementType() { }

	// RVA: 0x216A898 Offset: 0x216A898 VA: 0x216A898
	public void set_movementType(ScrollRect.MovementType value) { }

	// RVA: 0x216A8A0 Offset: 0x216A8A0 VA: 0x216A8A0
	public float get_elasticity() { }

	// RVA: 0x216A8A8 Offset: 0x216A8A8 VA: 0x216A8A8
	public void set_elasticity(float value) { }

	// RVA: 0x216A8B0 Offset: 0x216A8B0 VA: 0x216A8B0
	public bool get_inertia() { }

	// RVA: 0x216A8B8 Offset: 0x216A8B8 VA: 0x216A8B8
	public void set_inertia(bool value) { }

	// RVA: 0x216A8C4 Offset: 0x216A8C4 VA: 0x216A8C4
	public float get_decelerationRate() { }

	// RVA: 0x216A8CC Offset: 0x216A8CC VA: 0x216A8CC
	public void set_decelerationRate(float value) { }

	// RVA: 0x216A8D4 Offset: 0x216A8D4 VA: 0x216A8D4
	public float get_scrollSensitivity() { }

	// RVA: 0x216A8DC Offset: 0x216A8DC VA: 0x216A8DC
	public void set_scrollSensitivity(float value) { }

	// RVA: 0x216A8E4 Offset: 0x216A8E4 VA: 0x216A8E4
	public RectTransform get_viewport() { }

	// RVA: 0x216A8EC Offset: 0x216A8EC VA: 0x216A8EC
	public void set_viewport(RectTransform value) { }

	// RVA: 0x216A9B0 Offset: 0x216A9B0 VA: 0x216A9B0
	public Scrollbar get_horizontalScrollbar() { }

	// RVA: 0x216A9B8 Offset: 0x216A9B8 VA: 0x216A9B8
	public void set_horizontalScrollbar(Scrollbar value) { }

	// RVA: 0x216AB2C Offset: 0x216AB2C VA: 0x216AB2C
	public Scrollbar get_verticalScrollbar() { }

	// RVA: 0x216AB34 Offset: 0x216AB34 VA: 0x216AB34
	public void set_verticalScrollbar(Scrollbar value) { }

	// RVA: 0x216ACA8 Offset: 0x216ACA8 VA: 0x216ACA8
	public ScrollRect.ScrollbarVisibility get_horizontalScrollbarVisibility() { }

	// RVA: 0x216ACB0 Offset: 0x216ACB0 VA: 0x216ACB0
	public void set_horizontalScrollbarVisibility(ScrollRect.ScrollbarVisibility value) { }

	// RVA: 0x216ACB8 Offset: 0x216ACB8 VA: 0x216ACB8
	public ScrollRect.ScrollbarVisibility get_verticalScrollbarVisibility() { }

	// RVA: 0x216ACC0 Offset: 0x216ACC0 VA: 0x216ACC0
	public void set_verticalScrollbarVisibility(ScrollRect.ScrollbarVisibility value) { }

	// RVA: 0x216ACC8 Offset: 0x216ACC8 VA: 0x216ACC8
	public float get_horizontalScrollbarSpacing() { }

	// RVA: 0x216ACD0 Offset: 0x216ACD0 VA: 0x216ACD0
	public void set_horizontalScrollbarSpacing(float value) { }

	// RVA: 0x216AD6C Offset: 0x216AD6C VA: 0x216AD6C
	public float get_verticalScrollbarSpacing() { }

	// RVA: 0x216AD74 Offset: 0x216AD74 VA: 0x216AD74
	public void set_verticalScrollbarSpacing(float value) { }

	// RVA: 0x216AD7C Offset: 0x216AD7C VA: 0x216AD7C
	public ScrollRect.ScrollRectEvent get_onValueChanged() { }

	// RVA: 0x216AD84 Offset: 0x216AD84 VA: 0x216AD84
	public void set_onValueChanged(ScrollRect.ScrollRectEvent value) { }

	// RVA: 0x216AD8C Offset: 0x216AD8C VA: 0x216AD8C
	protected RectTransform get_viewRect() { }

	// RVA: 0x216AE80 Offset: 0x216AE80 VA: 0x216AE80
	public Vector2 get_velocity() { }

	// RVA: 0x216AE88 Offset: 0x216AE88 VA: 0x216AE88
	public void set_velocity(Vector2 value) { }

	// RVA: 0x216AE90 Offset: 0x216AE90 VA: 0x216AE90
	private RectTransform get_rectTransform() { }

	// RVA: 0x216AF28 Offset: 0x216AF28 VA: 0x216AF28
	protected void .ctor() { }

	// RVA: 0x216B064 Offset: 0x216B064 VA: 0x216B064 Slot: 38
	public virtual void Rebuild(CanvasUpdate executing) { }

	// RVA: 0x216BD34 Offset: 0x216BD34 VA: 0x216BD34 Slot: 39
	public virtual void LayoutComplete() { }

	// RVA: 0x216BD38 Offset: 0x216BD38 VA: 0x216BD38 Slot: 40
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x216B118 Offset: 0x216B118 VA: 0x216B118
	private void UpdateCachedData() { }

	// RVA: 0x216BD3C Offset: 0x216BD3C VA: 0x216BD3C Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x216BEDC Offset: 0x216BEDC VA: 0x216BEDC Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x216C0EC Offset: 0x216C0EC VA: 0x216C0EC Slot: 9
	public override bool IsActive() { }

	// RVA: 0x216C17C Offset: 0x216C17C VA: 0x216C17C
	private void EnsureLayoutHasRebuilt() { }

	// RVA: 0x216C200 Offset: 0x216C200 VA: 0x216C200 Slot: 41
	public virtual void StopMovement() { }

	// RVA: 0x216C26C Offset: 0x216C26C VA: 0x216C26C Slot: 42
	public virtual void OnScroll(PointerEventData data) { }

	// RVA: 0x216C554 Offset: 0x216C554 VA: 0x216C554 Slot: 43
	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	// RVA: 0x216C5DC Offset: 0x216C5DC VA: 0x216C5DC Slot: 44
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x216C70C Offset: 0x216C70C VA: 0x216C70C Slot: 45
	public virtual void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x216C730 Offset: 0x216C730 VA: 0x216C730 Slot: 46
	public virtual void OnDrag(PointerEventData eventData) { }

	// RVA: 0x216CA20 Offset: 0x216CA20 VA: 0x216CA20 Slot: 47
	protected virtual void SetContentAnchoredPosition(Vector2 position) { }

	// RVA: 0x216CB38 Offset: 0x216CB38 VA: 0x216CB38 Slot: 48
	protected virtual void LateUpdate() { }

	// RVA: 0x216BC58 Offset: 0x216BC58 VA: 0x216BC58
	protected void UpdatePrevData() { }

	// RVA: 0x216BA40 Offset: 0x216BA40 VA: 0x216BA40
	private void UpdateScrollbars(Vector2 offset) { }

	// RVA: 0x216D1CC Offset: 0x216D1CC VA: 0x216D1CC
	public Vector2 get_normalizedPosition() { }

	// RVA: 0x216D5C0 Offset: 0x216D5C0 VA: 0x216D5C0
	public void set_normalizedPosition(Vector2 value) { }

	// RVA: 0x216D318 Offset: 0x216D318 VA: 0x216D318
	public float get_horizontalNormalizedPosition() { }

	// RVA: 0x216D614 Offset: 0x216D614 VA: 0x216D614
	public void set_horizontalNormalizedPosition(float value) { }

	// RVA: 0x216D470 Offset: 0x216D470 VA: 0x216D470
	public float get_verticalNormalizedPosition() { }

	// RVA: 0x216D628 Offset: 0x216D628 VA: 0x216D628
	public void set_verticalNormalizedPosition(float value) { }

	// RVA: 0x216D63C Offset: 0x216D63C VA: 0x216D63C
	private void SetHorizontalNormalizedPosition(float value) { }

	// RVA: 0x216D650 Offset: 0x216D650 VA: 0x216D650
	private void SetVerticalNormalizedPosition(float value) { }

	// RVA: 0x216D664 Offset: 0x216D664 VA: 0x216D664 Slot: 49
	protected virtual void SetNormalizedPosition(float value, int axis) { }

	// RVA: 0x216C974 Offset: 0x216C974 VA: 0x216C974
	private static float RubberDelta(float overStretching, float viewSize) { }

	// RVA: 0x216D87C Offset: 0x216D87C VA: 0x216D87C Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x216D880 Offset: 0x216D880 VA: 0x216D880
	private bool get_hScrollingNeeded() { }

	// RVA: 0x216D8E8 Offset: 0x216D8E8 VA: 0x216D8E8
	private bool get_vScrollingNeeded() { }

	// RVA: 0x216D950 Offset: 0x216D950 VA: 0x216D950 Slot: 50
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: 0x216D954 Offset: 0x216D954 VA: 0x216D954 Slot: 51
	public virtual void CalculateLayoutInputVertical() { }

	// RVA: 0x216D958 Offset: 0x216D958 VA: 0x216D958 Slot: 52
	public virtual float get_minWidth() { }

	// RVA: 0x216D960 Offset: 0x216D960 VA: 0x216D960 Slot: 53
	public virtual float get_preferredWidth() { }

	// RVA: 0x216D968 Offset: 0x216D968 VA: 0x216D968 Slot: 54
	public virtual float get_flexibleWidth() { }

	// RVA: 0x216D970 Offset: 0x216D970 VA: 0x216D970 Slot: 55
	public virtual float get_minHeight() { }

	// RVA: 0x216D978 Offset: 0x216D978 VA: 0x216D978 Slot: 56
	public virtual float get_preferredHeight() { }

	// RVA: 0x216D980 Offset: 0x216D980 VA: 0x216D980 Slot: 57
	public virtual float get_flexibleHeight() { }

	// RVA: 0x216D988 Offset: 0x216D988 VA: 0x216D988 Slot: 58
	public virtual int get_layoutPriority() { }

	// RVA: 0x216D990 Offset: 0x216D990 VA: 0x216D990 Slot: 59
	public virtual void SetLayoutHorizontal() { }

	// RVA: 0x216E054 Offset: 0x216E054 VA: 0x216E054 Slot: 60
	public virtual void SetLayoutVertical() { }

	// RVA: 0x216D224 Offset: 0x216D224 VA: 0x216D224
	private void UpdateScrollbarVisibility() { }

	// RVA: 0x216E4D8 Offset: 0x216E4D8 VA: 0x216E4D8
	private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollRect.ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar) { }

	// RVA: 0x216E1B0 Offset: 0x216E1B0 VA: 0x216E1B0
	private void UpdateScrollbarLayout() { }

	// RVA: 0x216B4E4 Offset: 0x216B4E4 VA: 0x216B4E4
	protected void UpdateBounds() { }

	// RVA: 0x216E5DC Offset: 0x216E5DC VA: 0x216E5DC
	internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos) { }

	// RVA: 0x216DF60 Offset: 0x216DF60 VA: 0x216DF60
	private Bounds GetBounds() { }

	// RVA: 0x216E71C Offset: 0x216E71C VA: 0x216E71C
	internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix) { }

	// RVA: 0x216C518 Offset: 0x216C518 VA: 0x216C518
	private Vector2 CalculateOffset(Vector2 delta) { }

	// RVA: 0x216E920 Offset: 0x216E920 VA: 0x216E920
	internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, ScrollRect.MovementType movementType, ref Vector2 delta) { }

	// RVA: 0x216ACD8 Offset: 0x216ACD8 VA: 0x216ACD8
	protected void SetDirty() { }

	// RVA: 0x216A8F4 Offset: 0x216A8F4 VA: 0x216A8F4
	protected void SetDirtyCaching() { }

	// RVA: 0x216EB14 Offset: 0x216EB14 VA: 0x216EB14 Slot: 23
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: 
