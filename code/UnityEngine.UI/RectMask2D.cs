// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300905-300993

public class RectMask2D : UIBehaviour, IClipper, ICanvasRaycastFilter // TypeDefIndex: 4792
{
	// Fields
	private readonly RectangularVertexClipper m_VertexClipper; // 0x18
	private RectTransform m_RectTransform; // 0x20
	private HashSet<MaskableGraphic> m_MaskableTargets; // 0x28
	private HashSet<IClippable> m_ClipTargets; // 0x30
	private bool m_ShouldRecalculateClipRects; // 0x38
	private List<RectMask2D> m_Clippers; // 0x40
	private Rect m_LastClipRectCanvasSpace; // 0x48
	private bool m_ForceClip; // 0x58
	[SerializeField] // RVA: 0xDEB2D0 Offset: 0xDEB2D0 VA: 0xDEB2D0
	private Vector4 m_Padding; // 0x5C
	[SerializeField] // RVA: 0xDEB2E0 Offset: 0xDEB2E0 VA: 0xDEB2E0
	private Vector2Int m_Softness; // 0x6C
	private Canvas m_Canvas; // 0x78
	private Vector3[] m_Corners; // 0x80

	// Properties
	public Vector4 padding { get; set; }
	public Vector2Int softness { get; set; }
	private Canvas Canvas { get; }
	public Rect canvasRect { get; }
	public RectTransform rectTransform { get; }
	private Rect rootCanvasRect { get; }

	// Methods

	// RVA: 0x2166E8C Offset: 0x2166E8C VA: 0x2166E8C
	public Vector4 get_padding() { }

	// RVA: 0x2166E98 Offset: 0x2166E98 VA: 0x2166E98
	public void set_padding(Vector4 value) { }

	// RVA: 0x2166EA4 Offset: 0x2166EA4 VA: 0x2166EA4
	public Vector2Int get_softness() { }

	// RVA: 0x2166EAC Offset: 0x2166EAC VA: 0x2166EAC
	public void set_softness(Vector2Int value) { }

	// RVA: 0x2166F84 Offset: 0x2166F84 VA: 0x2166F84
	private Canvas get_Canvas() { }

	// RVA: 0x21670BC Offset: 0x21670BC VA: 0x21670BC
	public Rect get_canvasRect() { }

	// RVA: 0x2167108 Offset: 0x2167108 VA: 0x2167108
	public RectTransform get_rectTransform() { }

	// RVA: 0x21672F0 Offset: 0x21672F0 VA: 0x21672F0
	protected void .ctor() { }

	// RVA: 0x2167454 Offset: 0x2167454 VA: 0x2167454 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2167490 Offset: 0x2167490 VA: 0x2167490 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2167538 Offset: 0x2167538 VA: 0x2167538 Slot: 19
	public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	// RVA: 0x2167630 Offset: 0x2167630 VA: 0x2167630
	private Rect get_rootCanvasRect() { }

	// RVA: 0x2167764 Offset: 0x2167764 VA: 0x2167764 Slot: 20
	public virtual void PerformClipping() { }

	// RVA: 0x2167EA4 Offset: 0x2167EA4 VA: 0x2167EA4 Slot: 21
	public virtual void UpdateClipSoftness() { }

	// RVA: 0x2165740 Offset: 0x2165740 VA: 0x2165740
	public void AddClippable(IClippable clippable) { }

	// RVA: 0x21655B8 Offset: 0x21655B8 VA: 0x21655B8
	public void RemoveClippable(IClippable clippable) { }

	// RVA: 0x2168158 Offset: 0x2168158 VA: 0x2168158 Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x2168184 Offset: 0x2168184 VA: 0x2168184 Slot: 15
	protected override void OnCanvasHierarchyChanged() { }
}

// Namespace: UnityEngine.UI
[AddComponentMenu] // RVA: 0xDE95D4 Offset: 0xDE95D4 VA: 0xDE95D4
[SelectionBaseAttribute] // RVA: 0xDE95D4 Offset: 0xDE95D4 VA: 0xDE95D4
[ExecuteAlways] // RVA: 0xDE95D4 Offset: 0xDE95D4 VA: 0xDE95D4
[DisallowMultipleComponent] // RVA: 0xDE95D4 Offset: 0xDE95D4 VA: 0xDE95D4
[RequireComponent] // RVA: 0xDE95D4 Offset: 0xDE95D4 VA: 0xDE95D4
