// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579139-579183

internal class CanvasChartMesh : ChartMeshBase // TypeDefIndex: 11695
{
	// Fields
	private VertexHelper mVHWrapAround; // 0x58
	private List<UIVertex> mListWrapAround; // 0x60
	private UIVertex[] mTmpQuad; // 0x68
	private bool mTextOnly; // 0x70

	// Methods

	// RVA: 0x1DA99EC Offset: 0x1DA99EC VA: 0x1DA99EC
	public void .ctor(bool forText) { }

	// RVA: 0x1DAF004 Offset: 0x1DAF004 VA: 0x1DAF004
	public void .ctor(VertexHelper wrapAround) { }

	// RVA: 0x1DAF078 Offset: 0x1DAF078 VA: 0x1DAF078
	public void .ctor(List<UIVertex> wrapAround) { }

	// RVA: 0x1DAF0EC Offset: 0x1DAF0EC VA: 0x1DAF0EC
	public void WrapAround(VertexHelper wrapAround) { }

	// RVA: 0x1DAF124 Offset: 0x1DAF124 VA: 0x1DAF124
	public void WrapAround(List<UIVertex> wrapAround) { }

	// RVA: 0x1DAF15C Offset: 0x1DAF15C VA: 0x1DAF15C Slot: 19
	public override BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData) { }

	// RVA: 0x1DAF174 Offset: 0x1DAF174 VA: 0x1DAF174
	private UIVertex FloorVertex(UIVertex vertex) { }

	// RVA: 0x1DAF238 Offset: 0x1DAF238 VA: 0x1DAF238 Slot: 20
	public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom) { }

	// RVA: 0x1DAF4DC Offset: 0x1DAF4DC VA: 0x1DAF4DC Slot: 21
	public override void AddXYRect(Rect rect, int subMeshGroup, float depth) { }

	// RVA: 0x1DAF820 Offset: 0x1DAF820 VA: 0x1DAF820 Slot: 22
	public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition) { }

	// RVA: 0x1DAF824 Offset: 0x1DAF824 VA: 0x1DAF824 Slot: 23
	public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition) { }
}

// Namespace: ChartAndGraph
