// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 299641-299698

public class ContentSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController // TypeDefIndex: 4761
{
	// Fields
	[SerializeField] // RVA: 0xDEAFBC Offset: 0xDEAFBC VA: 0xDEAFBC
	protected ContentSizeFitter.FitMode m_HorizontalFit; // 0x18
	[SerializeField] // RVA: 0xDEAFCC Offset: 0xDEAFCC VA: 0xDEAFCC
	protected ContentSizeFitter.FitMode m_VerticalFit; // 0x1C
	private RectTransform m_Rect; // 0x20
	private DrivenRectTransformTracker m_Tracker; // 0x28

	// Properties
	public ContentSizeFitter.FitMode horizontalFit { get; set; }
	public ContentSizeFitter.FitMode verticalFit { get; set; }
	private RectTransform rectTransform { get; }

	// Methods

	// RVA: 0x1A6C1FC Offset: 0x1A6C1FC VA: 0x1A6C1FC
	public ContentSizeFitter.FitMode get_horizontalFit() { }

	// RVA: 0x1A6C204 Offset: 0x1A6C204 VA: 0x1A6C204
	public void set_horizontalFit(ContentSizeFitter.FitMode value) { }

	// RVA: 0x1A6C318 Offset: 0x1A6C318 VA: 0x1A6C318
	public ContentSizeFitter.FitMode get_verticalFit() { }

	// RVA: 0x1A6C320 Offset: 0x1A6C320 VA: 0x1A6C320
	public void set_verticalFit(ContentSizeFitter.FitMode value) { }

	// RVA: 0x1A6C39C Offset: 0x1A6C39C VA: 0x1A6C39C
	private RectTransform get_rectTransform() { }

	// RVA: 0x1A6C434 Offset: 0x1A6C434 VA: 0x1A6C434
	protected void .ctor() { }

	// RVA: 0x1A6C43C Offset: 0x1A6C43C VA: 0x1A6C43C Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A6C440 Offset: 0x1A6C440 VA: 0x1A6C440 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A6C4C4 Offset: 0x1A6C4C4 VA: 0x1A6C4C4 Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x1A6C4C8 Offset: 0x1A6C4C8 VA: 0x1A6C4C8
	private void HandleSelfFittingAlongAxis(int axis) { }

	// RVA: 0x1A6C598 Offset: 0x1A6C598 VA: 0x1A6C598 Slot: 19
	public virtual void SetLayoutHorizontal() { }

	// RVA: 0x1A6C5C8 Offset: 0x1A6C5C8 VA: 0x1A6C5C8 Slot: 20
	public virtual void SetLayoutVertical() { }

	// RVA: 0x1A6C280 Offset: 0x1A6C280 VA: 0x1A6C280
	protected void SetDirty() { }
}

// Namespace: 
