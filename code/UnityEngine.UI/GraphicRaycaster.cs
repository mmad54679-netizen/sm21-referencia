// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 298051-298114

public class GraphicRaycaster : BaseRaycaster // TypeDefIndex: 4729
{
	// Fields
	protected const int kNoEventMaskSet = -1;
	[FormerlySerializedAsAttribute] // RVA: 0xDEA5FC Offset: 0xDEA5FC VA: 0xDEA5FC
	[SerializeField] // RVA: 0xDEA5FC Offset: 0xDEA5FC VA: 0xDEA5FC
	private bool m_IgnoreReversedGraphics; // 0x20
	[FormerlySerializedAsAttribute] // RVA: 0xDEA648 Offset: 0xDEA648 VA: 0xDEA648
	[SerializeField] // RVA: 0xDEA648 Offset: 0xDEA648 VA: 0xDEA648
	private GraphicRaycaster.BlockingObjects m_BlockingObjects; // 0x24
	[SerializeField] // RVA: 0xDEA694 Offset: 0xDEA694 VA: 0xDEA694
	protected LayerMask m_BlockingMask; // 0x28
	private Canvas m_Canvas; // 0x30
	private List<Graphic> m_RaycastResults; // 0x38
	private static readonly List<Graphic> s_SortedGraphics; // 0x0

	// Properties
	public override int sortOrderPriority { get; }
	public override int renderOrderPriority { get; }
	public bool ignoreReversedGraphics { get; set; }
	public GraphicRaycaster.BlockingObjects blockingObjects { get; set; }
	private Canvas canvas { get; }
	public override Camera eventCamera { get; }

	// Methods

	// RVA: 0x208F924 Offset: 0x208F924 VA: 0x208F924 Slot: 20
	public override int get_sortOrderPriority() { }

	// RVA: 0x208FA14 Offset: 0x208FA14 VA: 0x208FA14 Slot: 21
	public override int get_renderOrderPriority() { }

	// RVA: 0x208FA78 Offset: 0x208FA78 VA: 0x208FA78
	public bool get_ignoreReversedGraphics() { }

	// RVA: 0x208FA80 Offset: 0x208FA80 VA: 0x208FA80
	public void set_ignoreReversedGraphics(bool value) { }

	// RVA: 0x208FA8C Offset: 0x208FA8C VA: 0x208FA8C
	public GraphicRaycaster.BlockingObjects get_blockingObjects() { }

	// RVA: 0x208FA94 Offset: 0x208FA94 VA: 0x208FA94
	public void set_blockingObjects(GraphicRaycaster.BlockingObjects value) { }

	// RVA: 0x208FA9C Offset: 0x208FA9C VA: 0x208FA9C
	protected void .ctor() { }

	// RVA: 0x208F97C Offset: 0x208F97C VA: 0x208F97C
	private Canvas get_canvas() { }

	// RVA: 0x208FB24 Offset: 0x208FB24 VA: 0x208FB24 Slot: 17
	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	// RVA: 0x2090F44 Offset: 0x2090F44 VA: 0x2090F44 Slot: 18
	public override Camera get_eventCamera() { }

	// RVA: 0x2090A9C Offset: 0x2090A9C VA: 0x2090A9C
	private static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results) { }

	// RVA: 0x209108C Offset: 0x209108C VA: 0x209108C
	private static void .cctor() { }
}

// Namespace: 
