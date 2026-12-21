// namespace: ChartAndGraph.Axis
// kind: class
// source: dump.cs lines 582494-582550

internal class CanvasAxisGenerator : Image, IAxisGenerator // TypeDefIndex: 11767
{
	// Fields
	private MeshRenderer mRenderer; // 0xF8
	private MeshFilter mFilter; // 0x100
	private Mesh mCleanMesh; // 0x108
	private List<BillboardText> mTexts; // 0x110
	private AxisBase mAxis; // 0x118
	private AnyChart mParent; // 0x120
	private ChartOrientation mOrientation; // 0x128
	private bool mIsSubDivisions; // 0x12C
	private Material mDispose; // 0x130
	private Material mMaterial; // 0x138
	private CanvasChartMesh mMesh; // 0x140
	private float mTiling; // 0x148
	private double mScrollOffset; // 0x150

	// Methods

	// RVA: 0x1301AF4 Offset: 0x1301AF4 VA: 0x1301AF4 Slot: 44
	protected override void OnPopulateMesh(VertexHelper vh) { }

	// RVA: 0x1301C04 Offset: 0x1301C04 VA: 0x1301C04
	private void AddToCanvasChartMesh(CanvasChartMesh mesh) { }

	// RVA: 0x1301C98 Offset: 0x1301C98 VA: 0x1301C98 Slot: 43
	protected override void OnPopulateMesh(Mesh m) { }

	// RVA: 0x1301E04 Offset: 0x1301E04 VA: 0x1301E04 Slot: 91
	public void FixLabels(AnyChart parent) { }

	// RVA: 0x1302754 Offset: 0x1302754 VA: 0x1302754 Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x13028C8 Offset: 0x13028C8 VA: 0x13028C8 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x1302984 Offset: 0x1302984 VA: 0x1302984
	private float GetTiling(MaterialTiling tiling) { }

	// RVA: 0x13021E0 Offset: 0x13021E0 VA: 0x13021E0 Slot: 92
	public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions) { }

	// RVA: 0x1302A54 Offset: 0x1302A54 VA: 0x1302A54 Slot: 93
	protected virtual void Update() { }

	// RVA: 0x1302B90 Offset: 0x1302B90 VA: 0x1302B90 Slot: 90
	public GameObject GetGameObject() { }

	// RVA: 0x1302B98 Offset: 0x1302B98 VA: 0x1302B98 Slot: 89
	public Object This() { }

	// RVA: 0x1302B9C Offset: 0x1302B9C VA: 0x1302B9C
	public void .ctor() { }
}

// Namespace: ChartAndGraph.Axis
