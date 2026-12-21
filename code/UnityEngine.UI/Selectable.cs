// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 301643-301892

public class Selectable : UIBehaviour, IMoveHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler // TypeDefIndex: 4802
{
	// Fields
	protected static Selectable[] s_Selectables; // 0x0
	protected static int s_SelectableCount; // 0x8
	private bool m_EnableCalled; // 0x18
	[FormerlySerializedAsAttribute] // RVA: 0xDEB50C Offset: 0xDEB50C VA: 0xDEB50C
	[SerializeField] // RVA: 0xDEB50C Offset: 0xDEB50C VA: 0xDEB50C
	private Navigation m_Navigation; // 0x20
	[FormerlySerializedAsAttribute] // RVA: 0xDEB558 Offset: 0xDEB558 VA: 0xDEB558
	[SerializeField] // RVA: 0xDEB558 Offset: 0xDEB558 VA: 0xDEB558
	private Selectable.Transition m_Transition; // 0x48
	[FormerlySerializedAsAttribute] // RVA: 0xDEB5A4 Offset: 0xDEB5A4 VA: 0xDEB5A4
	[SerializeField] // RVA: 0xDEB5A4 Offset: 0xDEB5A4 VA: 0xDEB5A4
	private ColorBlock m_Colors; // 0x4C
	[FormerlySerializedAsAttribute] // RVA: 0xDEB5F0 Offset: 0xDEB5F0 VA: 0xDEB5F0
	[SerializeField] // RVA: 0xDEB5F0 Offset: 0xDEB5F0 VA: 0xDEB5F0
	private SpriteState m_SpriteState; // 0xA8
	[FormerlySerializedAsAttribute] // RVA: 0xDEB63C Offset: 0xDEB63C VA: 0xDEB63C
	[SerializeField] // RVA: 0xDEB63C Offset: 0xDEB63C VA: 0xDEB63C
	private AnimationTriggers m_AnimationTriggers; // 0xC8
	[TooltipAttribute] // RVA: 0xDEB688 Offset: 0xDEB688 VA: 0xDEB688
	[SerializeField] // RVA: 0xDEB688 Offset: 0xDEB688 VA: 0xDEB688
	private bool m_Interactable; // 0xD0
	[FormerlySerializedAsAttribute] // RVA: 0xDEB6D4 Offset: 0xDEB6D4 VA: 0xDEB6D4
	[FormerlySerializedAsAttribute] // RVA: 0xDEB6D4 Offset: 0xDEB6D4 VA: 0xDEB6D4
	[SerializeField] // RVA: 0xDEB6D4 Offset: 0xDEB6D4 VA: 0xDEB6D4
	private Graphic m_TargetGraphic; // 0xD8
	private bool m_GroupsAllowInteraction; // 0xE0
	protected int m_CurrentIndex; // 0xE4
	[CompilerGeneratedAttribute] // RVA: 0xDEB744 Offset: 0xDEB744 VA: 0xDEB744
	private bool <isPointerInside>k__BackingField; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xDEB754 Offset: 0xDEB754 VA: 0xDEB754
	private bool <isPointerDown>k__BackingField; // 0xE9
	[CompilerGeneratedAttribute] // RVA: 0xDEB764 Offset: 0xDEB764 VA: 0xDEB764
	private bool <hasSelection>k__BackingField; // 0xEA
	private readonly List<CanvasGroup> m_CanvasGroupCache; // 0xF0

	// Properties
	public static Selectable[] allSelectablesArray { get; }
	public static int allSelectableCount { get; }
	[ObsoleteAttribute] // RVA: 0xDED8FC Offset: 0xDED8FC VA: 0xDED8FC
	public static List<Selectable> allSelectables { get; }
	public Navigation navigation { get; set; }
	public Selectable.Transition transition { get; set; }
	public ColorBlock colors { get; set; }
	public SpriteState spriteState { get; set; }
	public AnimationTriggers animationTriggers { get; set; }
	public Graphic targetGraphic { get; set; }
	public bool interactable { get; set; }
	private bool isPointerInside { get; set; }
	private bool isPointerDown { get; set; }
	private bool hasSelection { get; set; }
	public Image image { get; set; }
	public Animator animator { get; }
	protected Selectable.SelectionState currentSelectionState { get; }

	// Methods

	// RVA: 0x2170ED4 Offset: 0x2170ED4 VA: 0x2170ED4
	public static Selectable[] get_allSelectablesArray() { }

	// RVA: 0x2170F74 Offset: 0x2170F74 VA: 0x2170F74
	public static int get_allSelectableCount() { }

	// RVA: 0x2170FDC Offset: 0x2170FDC VA: 0x2170FDC
	public static List<Selectable> get_allSelectables() { }

	// RVA: 0x2171070 Offset: 0x2171070 VA: 0x2171070
	public static int AllSelectablesNoAlloc(Selectable[] selectables) { }

	// RVA: 0x2171154 Offset: 0x2171154 VA: 0x2171154
	public Navigation get_navigation() { }

	// RVA: 0x2171168 Offset: 0x2171168 VA: 0x2171168
	public void set_navigation(Navigation value) { }

	// RVA: 0x217126C Offset: 0x217126C VA: 0x217126C
	public Selectable.Transition get_transition() { }

	// RVA: 0x2171274 Offset: 0x2171274 VA: 0x2171274
	public void set_transition(Selectable.Transition value) { }

	// RVA: 0x21712F0 Offset: 0x21712F0 VA: 0x21712F0
	public ColorBlock get_colors() { }

	// RVA: 0x2171300 Offset: 0x2171300 VA: 0x2171300
	public void set_colors(ColorBlock value) { }

	// RVA: 0x21713A0 Offset: 0x21713A0 VA: 0x21713A0
	public SpriteState get_spriteState() { }

	// RVA: 0x21713B0 Offset: 0x21713B0 VA: 0x21713B0
	public void set_spriteState(SpriteState value) { }

	// RVA: 0x2171438 Offset: 0x2171438 VA: 0x2171438
	public AnimationTriggers get_animationTriggers() { }

	// RVA: 0x2171440 Offset: 0x2171440 VA: 0x2171440
	public void set_animationTriggers(AnimationTriggers value) { }

	// RVA: 0x21714BC Offset: 0x21714BC VA: 0x21714BC
	public Graphic get_targetGraphic() { }

	// RVA: 0x21714C4 Offset: 0x21714C4 VA: 0x21714C4
	public void set_targetGraphic(Graphic value) { }

	// RVA: 0x2171540 Offset: 0x2171540 VA: 0x2171540
	public bool get_interactable() { }

	// RVA: 0x2171548 Offset: 0x2171548 VA: 0x2171548
	public void set_interactable(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED118 Offset: 0xDED118 VA: 0xDED118
	// RVA: 0x21716D0 Offset: 0x21716D0 VA: 0x21716D0
	private bool get_isPointerInside() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED128 Offset: 0xDED128 VA: 0xDED128
	// RVA: 0x21716D8 Offset: 0x21716D8 VA: 0x21716D8
	private void set_isPointerInside(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED138 Offset: 0xDED138 VA: 0xDED138
	// RVA: 0x21716E4 Offset: 0x21716E4 VA: 0x21716E4
	private bool get_isPointerDown() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED148 Offset: 0xDED148 VA: 0xDED148
	// RVA: 0x21716EC Offset: 0x21716EC VA: 0x21716EC
	private void set_isPointerDown(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED158 Offset: 0xDED158 VA: 0xDED158
	// RVA: 0x21716F8 Offset: 0x21716F8 VA: 0x21716F8
	private bool get_hasSelection() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED168 Offset: 0xDED168 VA: 0xDED168
	// RVA: 0x2171700 Offset: 0x2171700 VA: 0x2171700
	private void set_hasSelection(bool value) { }

	// RVA: 0x216F008 Offset: 0x216F008 VA: 0x216F008
	protected void .ctor() { }

	// RVA: 0x217170C Offset: 0x217170C VA: 0x217170C
	public Image get_image() { }

	// RVA: 0x2171790 Offset: 0x2171790 VA: 0x2171790
	public void set_image(Image value) { }

	// RVA: 0x2171798 Offset: 0x2171798 VA: 0x2171798
	public Animator get_animator() { }

	// RVA: 0x21717E8 Offset: 0x21717E8 VA: 0x21717E8 Slot: 4
	protected override void Awake() { }

	// RVA: 0x2171878 Offset: 0x2171878 VA: 0x2171878 Slot: 14
	protected override void OnCanvasGroupChanged() { }

	// RVA: 0x2171A2C Offset: 0x2171A2C VA: 0x2171A2C Slot: 24
	public virtual bool IsInteractable() { }

	// RVA: 0x2171A4C Offset: 0x2171A4C VA: 0x2171A4C Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x216F3F4 Offset: 0x216F3F4 VA: 0x216F3F4 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2171AAC Offset: 0x2171AAC VA: 0x2171AAC Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x21711FC Offset: 0x21711FC VA: 0x21711FC
	private void OnSetProperty() { }

	// RVA: 0x216F620 Offset: 0x216F620 VA: 0x216F620 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2171A50 Offset: 0x2171A50 VA: 0x2171A50
	protected Selectable.SelectionState get_currentSelectionState() { }

	// RVA: 0x2171AE0 Offset: 0x2171AE0 VA: 0x2171AE0 Slot: 25
	protected virtual void InstantClearState() { }

	// RVA: 0x2171EC4 Offset: 0x2171EC4 VA: 0x2171EC4 Slot: 26
	protected virtual void DoStateTransition(Selectable.SelectionState state, bool instant) { }

	// RVA: 0x2172068 Offset: 0x2172068 VA: 0x2172068
	public Selectable FindSelectable(Vector3 dir) { }

	// RVA: 0x21724EC Offset: 0x21724EC VA: 0x21724EC
	private static Vector3 GetPointOnRectEdge(RectTransform rect, Vector2 dir) { }

	// RVA: 0x2172720 Offset: 0x2172720 VA: 0x2172720
	private void Navigate(AxisEventData eventData, Selectable sel) { }

	// RVA: 0x217059C Offset: 0x217059C VA: 0x217059C Slot: 27
	public virtual Selectable FindSelectableOnLeft() { }

	// RVA: 0x2170700 Offset: 0x2170700 VA: 0x2170700 Slot: 28
	public virtual Selectable FindSelectableOnRight() { }

	// RVA: 0x2170864 Offset: 0x2170864 VA: 0x2170864 Slot: 29
	public virtual Selectable FindSelectableOnUp() { }

	// RVA: 0x21709C8 Offset: 0x21709C8 VA: 0x21709C8 Slot: 30
	public virtual Selectable FindSelectableOnDown() { }

	// RVA: 0x21704E0 Offset: 0x21704E0 VA: 0x21704E0 Slot: 31
	public virtual void OnMove(AxisEventData eventData) { }

	// RVA: 0x2171B70 Offset: 0x2171B70 VA: 0x2171B70
	private void StartColorTween(Color targetColor, bool instant) { }

	// RVA: 0x2171C68 Offset: 0x2171C68 VA: 0x2171C68
	private void DoSpriteSwap(Sprite newSprite) { }

	// RVA: 0x2171D20 Offset: 0x2171D20 VA: 0x2171D20
	private void TriggerAnimation(string triggername) { }

	// RVA: 0x21727E8 Offset: 0x21727E8 VA: 0x21727E8
	protected bool IsHighlighted() { }

	// RVA: 0x2172850 Offset: 0x2172850 VA: 0x2172850
	protected bool IsPressed() { }

	// RVA: 0x21728A8 Offset: 0x21728A8 VA: 0x21728A8
	private void EvaluateAndTransitionToSelectionState() { }

	// RVA: 0x216FFB4 Offset: 0x216FFB4 VA: 0x216FFB4 Slot: 32
	public virtual void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x2170228 Offset: 0x2170228 VA: 0x2170228 Slot: 33
	public virtual void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x2172950 Offset: 0x2172950 VA: 0x2172950 Slot: 34
	public virtual void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x217295C Offset: 0x217295C VA: 0x217295C Slot: 35
	public virtual void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x2172964 Offset: 0x2172964 VA: 0x2172964 Slot: 36
	public virtual void OnSelect(BaseEventData eventData) { }

	// RVA: 0x2172970 Offset: 0x2172970 VA: 0x2172970 Slot: 37
	public virtual void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x2172978 Offset: 0x2172978 VA: 0x2172978 Slot: 38
	public virtual void Select() { }

	// RVA: 0x2172AA4 Offset: 0x2172AA4 VA: 0x2172AA4
	private static void .cctor() { }
}

// Namespace: 
