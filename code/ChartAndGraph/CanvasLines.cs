// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 575116-575270

public class CanvasLines : EventHandlingGraphic // TypeDefIndex: 11621
{
	// Fields
	public float Thickness; // 0x160
	private float innerTile; // 0x164
	private int mMinModifyIndex; // 0x168
	private bool mFillRender; // 0x16C
	private bool mPointRender; // 0x16D
	private float mPointSize; // 0x170
	private Rect mFillRect; // 0x174
	private bool mStretchY; // 0x184
	private Material mCachedMaterial; // 0x188
	private List<CanvasLines.LineSegement> mLines; // 0x190
	private float mMinX; // 0x198
	private float mMinY; // 0x19C
	private float mMaxX; // 0x1A0
	private float mMaxY; // 0x1A4
	private UIVertex[] mTmpVerts; // 0x1A8
	[CompilerGeneratedAttribute] // RVA: 0xE49DE4 Offset: 0xE49DE4 VA: 0xE49DE4
	private bool <EnableOptimization>k__BackingField; // 0x1B0
	private Mesh mVHMesh; // 0x1B8
	private List<Vector3> mPositions; // 0x1C0
	private List<Vector2> mUvs; // 0x1C8
	private List<int> mTringles; // 0x1D0

	// Properties
	public float Tiling { get; set; }
	public bool EnableOptimization { get; set; }
	public override Material material { get; set; }
	protected override Vector2 Min { get; }
	protected override Vector2 Max { get; }
	protected override float MouseInThreshold { get; }

	// Methods

	// RVA: 0x1DAF828 Offset: 0x1DAF828 VA: 0x1DAF828
	public float get_Tiling() { }

	// RVA: 0x1DAF830 Offset: 0x1DAF830 VA: 0x1DAF830
	public void set_Tiling(float value) { }

	// RVA: 0x1DAF838 Offset: 0x1DAF838 VA: 0x1DAF838
	public void MakePointRender(float pointSize) { }

	// RVA: 0x1DAF848 Offset: 0x1DAF848 VA: 0x1DAF848
	public void MakeFillRender(Rect fillRect, bool stretchY) { }

	// RVA: 0x1DAF86C Offset: 0x1DAF86C VA: 0x1DAF86C
	public void .ctor() { }

	// RVA: 0x1DAF958 Offset: 0x1DAF958 VA: 0x1DAF958
	private void FindBoundingValues() { }

	// RVA: 0x1DAFB20 Offset: 0x1DAFB20 VA: 0x1DAFB20
	internal void ModifyLines(int minModifyIndex, List<Vector4> lines) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64FB0 Offset: 0xE64FB0 VA: 0xE64FB0
	// RVA: 0x1DAFCC8 Offset: 0x1DAFCC8 VA: 0x1DAFCC8
	public bool get_EnableOptimization() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64FC0 Offset: 0xE64FC0 VA: 0xE64FC0
	// RVA: 0x1DAFCD0 Offset: 0x1DAFCD0 VA: 0x1DAFCD0
	public void set_EnableOptimization(bool value) { }

	// RVA: 0x1DAFCDC Offset: 0x1DAFCDC VA: 0x1DAFCDC
	internal void SetLines(List<CanvasLines.LineSegement> lines) { }

	// RVA: 0x1DAFD48 Offset: 0x1DAFD48 VA: 0x1DAFD48 Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x1DAFDB0 Offset: 0x1DAFDB0 VA: 0x1DAFDB0
	private void GetSide(Vector3 point, Vector3 dir, Vector3 normal, float dist, float size, float z, out Vector3 p1, out Vector3 p2) { }

	// RVA: 0x1DAFF30 Offset: 0x1DAFF30 VA: 0x1DAFF30 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x1DAFFA8 Offset: 0x1DAFFA8 VA: 0x1DAFFA8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1DAFFB0 Offset: 0x1DAFFB0 VA: 0x1DAFFB0 Slot: 32
	public override Material get_material() { }

	// RVA: 0x1DAFFB8 Offset: 0x1DAFFB8 VA: 0x1DAFFB8 Slot: 33
	public override void set_material(Material value) { }

	// RVA: 0x1DB00F8 Offset: 0x1DB00F8 VA: 0x1DB00F8 Slot: 65
	protected override Vector2 get_Min() { }

	// RVA: 0x1DB012C Offset: 0x1DB012C VA: 0x1DB012C Slot: 66
	protected override Vector2 get_Max() { }

	// RVA: 0x1DB0160 Offset: 0x1DB0160 VA: 0x1DB0160 Slot: 69
	protected override float get_MouseInThreshold() { }

	// RVA: 0x1DB01F4 Offset: 0x1DB01F4 VA: 0x1DB01F4 Slot: 68
	protected override void SetUpHoverObject(ChartItemEffect hover, int index, int type, object data) { }

	// RVA: 0x1DB0848 Offset: 0x1DB0848 VA: 0x1DB0848 Slot: 70
	protected override void Pick(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData) { }

	// RVA: 0x1DB0DD8 Offset: 0x1DB0DD8 VA: 0x1DB0DD8 Slot: 67
	protected override void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE64FD0 Offset: 0xE64FD0 VA: 0xE64FD0
	// RVA: 0x1DB0F44 Offset: 0x1DB0F44 VA: 0x1DB0F44
	private IEnumerable<UIVertex> getDotVeritces() { }

	// RVA: 0x1DB0FFC Offset: 0x1DB0FFC VA: 0x1DB0FFC
	private Vector2 TransformUv(Vector2 uv) { }

	[IteratorStateMachineAttribute] // RVA: 0xE65034 Offset: 0xE65034 VA: 0xE65034
	// RVA: 0x1DB1000 Offset: 0x1DB1000 VA: 0x1DB1000
	private IEnumerable<UIVertex> getFillVeritces() { }

	[IteratorStateMachineAttribute] // RVA: 0xE65098 Offset: 0xE65098 VA: 0xE65098
	// RVA: 0x1DB10B8 Offset: 0x1DB10B8 VA: 0x1DB10B8
	private IEnumerable<UIVertex> getLineVertices() { }

	// RVA: 0x1DB1128 Offset: 0x1DB1128 VA: 0x1DB1128
	private IEnumerable<UIVertex> getVerices() { }

	// RVA: -1 Offset: -1
	private void WriteTo<T>(List<T> list, int index, T val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19247D8 Offset: 0x19247D8 VA: 0x19247D8
	|-CanvasLines.WriteTo<object>
	|
	|-RVA: 0x1924864 Offset: 0x1924864 VA: 0x1924864
	|-CanvasLines.WriteTo<Vector2>
	|
	|-RVA: 0x1924908 Offset: 0x1924908 VA: 0x1924908
	|-CanvasLines.WriteTo<Vector3>
	*/

	// RVA: 0x1DB1144 Offset: 0x1DB1144 VA: 0x1DB1144 Slot: 41
	protected override void UpdateGeometry() { }

	// RVA: 0x1DB1984 Offset: 0x1DB1984 VA: 0x1DB1984 Slot: 44
	protected override void OnPopulateMesh(VertexHelper vh) { }

	// RVA: 0x1DB0B44 Offset: 0x1DB0B44 VA: 0x1DB0B44
	private void PickLine(Vector3 mouse, out int segment, out int line, out object selectionData) { }

	// RVA: 0x1DB08A8 Offset: 0x1DB08A8 VA: 0x1DB08A8
	private void PickDot(Vector3 mouse, out int segment, out int point, out object selectionData) { }

	// RVA: 0x1DB1D80 Offset: 0x1DB1D80 VA: 0x1DB1D80
	private void TrimItem(float x1, float y1, float x2, float y2, bool xAxis, bool oposite, ref Vector2 from, ref Vector2 to) { }

	// RVA: 0x1DB0688 Offset: 0x1DB0688 VA: 0x1DB0688
	private void TrimLine(Rect r, ref Vector2 from, ref Vector2 to) { }
}

// Namespace: 
