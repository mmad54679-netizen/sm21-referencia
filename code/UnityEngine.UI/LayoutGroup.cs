// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300119-300288

public abstract class LayoutGroup : UIBehaviour, ILayoutElement, ILayoutGroup, ILayoutController // TypeDefIndex: 4775
{
	// Fields
	[SerializeField] // RVA: 0xDEB12C Offset: 0xDEB12C VA: 0xDEB12C
	protected RectOffset m_Padding; // 0x18
	[SerializeField] // RVA: 0xDEB13C Offset: 0xDEB13C VA: 0xDEB13C
	protected TextAnchor m_ChildAlignment; // 0x20
	private RectTransform m_Rect; // 0x28
	protected DrivenRectTransformTracker m_Tracker; // 0x30
	private Vector2 m_TotalMinSize; // 0x34
	private Vector2 m_TotalPreferredSize; // 0x3C
	private Vector2 m_TotalFlexibleSize; // 0x44
	private List<RectTransform> m_RectChildren; // 0x50

	// Properties
	public RectOffset padding { get; set; }
	public TextAnchor childAlignment { get; set; }
	protected RectTransform rectTransform { get; }
	protected List<RectTransform> rectChildren { get; }
	public virtual float minWidth { get; }
	public virtual float preferredWidth { get; }
	public virtual float flexibleWidth { get; }
	public virtual float minHeight { get; }
	public virtual float preferredHeight { get; }
	public virtual float flexibleHeight { get; }
	public virtual int layoutPriority { get; }
	private bool isRootLayoutGroup { get; }

	// Methods

	// RVA: 0x215F9A0 Offset: 0x215F9A0 VA: 0x215F9A0
	public RectOffset get_padding() { }

	// RVA: 0x215F9A8 Offset: 0x215F9A8 VA: 0x215F9A8
	public void set_padding(RectOffset value) { }

	// RVA: 0x215FA0C Offset: 0x215FA0C VA: 0x215FA0C
	public TextAnchor get_childAlignment() { }

	// RVA: 0x215FA14 Offset: 0x215FA14 VA: 0x215FA14
	public void set_childAlignment(TextAnchor value) { }

	// RVA: 0x215FA78 Offset: 0x215FA78 VA: 0x215FA78
	protected RectTransform get_rectTransform() { }

	// RVA: 0x215FB10 Offset: 0x215FB10 VA: 0x215FB10
	protected List<RectTransform> get_rectChildren() { }

	// RVA: 0x215FB18 Offset: 0x215FB18 VA: 0x215FB18 Slot: 28
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: -1 Offset: -1 Slot: 29
	public abstract void CalculateLayoutInputVertical();

	// RVA: 0x215FE28 Offset: 0x215FE28 VA: 0x215FE28 Slot: 30
	public virtual float get_minWidth() { }

	// RVA: 0x215FE44 Offset: 0x215FE44 VA: 0x215FE44 Slot: 31
	public virtual float get_preferredWidth() { }

	// RVA: 0x215FE60 Offset: 0x215FE60 VA: 0x215FE60 Slot: 32
	public virtual float get_flexibleWidth() { }

	// RVA: 0x215FE7C Offset: 0x215FE7C VA: 0x215FE7C Slot: 33
	public virtual float get_minHeight() { }

	// RVA: 0x215FE8C Offset: 0x215FE8C VA: 0x215FE8C Slot: 34
	public virtual float get_preferredHeight() { }

	// RVA: 0x215FE9C Offset: 0x215FE9C VA: 0x215FE9C Slot: 35
	public virtual float get_flexibleHeight() { }

	// RVA: 0x215FEAC Offset: 0x215FEAC VA: 0x215FEAC Slot: 36
	public virtual int get_layoutPriority() { }

	// RVA: -1 Offset: -1 Slot: 37
	public abstract void SetLayoutHorizontal();

	// RVA: -1 Offset: -1 Slot: 38
	public abstract void SetLayoutVertical();

	// RVA: 0x215FEB4 Offset: 0x215FEB4 VA: 0x215FEB4
	protected void .ctor() { }

	// RVA: 0x215FFB4 Offset: 0x215FFB4 VA: 0x215FFB4 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x21600CC Offset: 0x21600CC VA: 0x21600CC Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2160158 Offset: 0x2160158 VA: 0x2160158 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x215FE38 Offset: 0x215FE38 VA: 0x215FE38
	protected float GetTotalMinSize(int axis) { }

	// RVA: 0x215FE54 Offset: 0x215FE54 VA: 0x215FE54
	protected float GetTotalPreferredSize(int axis) { }

	// RVA: 0x215FE70 Offset: 0x215FE70 VA: 0x215FE70
	protected float GetTotalFlexibleSize(int axis) { }

	// RVA: 0x216015C Offset: 0x216015C VA: 0x216015C
	protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding) { }

	// RVA: 0x2160280 Offset: 0x2160280 VA: 0x2160280
	protected float GetAlignmentOnAxis(int axis) { }

	// RVA: 0x21602CC Offset: 0x21602CC VA: 0x21602CC
	protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis) { }

	// RVA: 0x216032C Offset: 0x216032C VA: 0x216032C
	protected void SetChildAlongAxis(RectTransform rect, int axis, float pos) { }

	// RVA: 0x21603E4 Offset: 0x21603E4 VA: 0x21603E4
	protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float scaleFactor) { }

	// RVA: 0x21605A4 Offset: 0x21605A4 VA: 0x21605A4
	protected void SetChildAlongAxis(RectTransform rect, int axis, float pos, float size) { }

	// RVA: 0x2160664 Offset: 0x2160664 VA: 0x2160664
	protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float size, float scaleFactor) { }

	// RVA: 0x2160838 Offset: 0x2160838 VA: 0x2160838
	private bool get_isRootLayoutGroup() { }

	// RVA: 0x2160984 Offset: 0x2160984 VA: 0x2160984 Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x21609C4 Offset: 0x21609C4 VA: 0x21609C4 Slot: 39
	protected virtual void OnTransformChildrenChanged() { }

	// RVA: -1 Offset: -1
	protected void SetProperty<T>(ref T currentValue, T newValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193D744 Offset: 0x193D744 VA: 0x193D744
	|-LayoutGroup.SetProperty<bool>
	|
	|-RVA: 0x193D7CC Offset: 0x193D7CC VA: 0x193D7CC
	|-LayoutGroup.SetProperty<int>
	|
	|-RVA: 0x193D854 Offset: 0x193D854 VA: 0x193D854
	|-LayoutGroup.SetProperty<Int32Enum>
	|-LayoutGroup.SetProperty<TextAnchor>
	|-LayoutGroup.SetProperty<GridLayoutGroup.Axis>
	|-LayoutGroup.SetProperty<GridLayoutGroup.Constraint>
	|-LayoutGroup.SetProperty<GridLayoutGroup.Corner>
	|
	|-RVA: 0x193D914 Offset: 0x193D914 VA: 0x193D914
	|-LayoutGroup.SetProperty<object>
	|-LayoutGroup.SetProperty<RectOffset>
	|
	|-RVA: 0x193D98C Offset: 0x193D98C VA: 0x193D98C
	|-LayoutGroup.SetProperty<float>
	|
	|-RVA: 0x193DA1C Offset: 0x193DA1C VA: 0x193DA1C
	|-LayoutGroup.SetProperty<Vector2>
	*/

	// RVA: 0x215FFDC Offset: 0x215FFDC VA: 0x215FFDC
	protected void SetDirty() { }

	[IteratorStateMachineAttribute] // RVA: 0xDEBFC4 Offset: 0xDEBFC4 VA: 0xDEBFC4
	// RVA: 0x21609C8 Offset: 0x21609C8 VA: 0x21609C8
	private IEnumerator DelayedSetDirty(RectTransform rectTransform) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDE9DD8 Offset: 0xDE9DD8 VA: 0xDE9DD8
