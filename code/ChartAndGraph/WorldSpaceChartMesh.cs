// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579341-579406

internal class WorldSpaceChartMesh : ChartMeshBase // TypeDefIndex: 11698
{
	// Fields
	private List<Vector3> mVertices; // 0x58
	private List<Vector2> mUv; // 0x60
	private List<int>[] mTringles; // 0x68
	private bool mIsCanvas; // 0x70

	// Methods

	// RVA: 0x15EF4C4 Offset: 0x15EF4C4 VA: 0x15EF4C4
	public void .ctor(bool isCanvas) { }

	// RVA: 0x15E826C Offset: 0x15E826C VA: 0x15E826C
	public void .ctor(int groups) { }

	// RVA: 0x15EF4FC Offset: 0x15EF4FC VA: 0x15EF4FC
	protected void ValidateMesh() { }

	// RVA: 0x15E16A0 Offset: 0x15E16A0 VA: 0x15E16A0
	public int AddVertex(UIVertex v) { }

	// RVA: 0x15EF69C Offset: 0x15EF69C VA: 0x15EF69C Slot: 19
	public override BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData) { }

	// RVA: 0x15EF59C Offset: 0x15EF59C VA: 0x15EF59C
	public int AddVertex(Vector3 pos, Vector2 uv) { }

	// RVA: 0x15E16B0 Offset: 0x15E16B0 VA: 0x15E16B0
	public void AddTringle(int x, int y, int z) { }

	// RVA: 0x15EF79C Offset: 0x15EF79C VA: 0x15EF79C
	protected void AddTringle(List<int> tringleList, int x, int y, int z) { }

	// RVA: 0x15EF834 Offset: 0x15EF834 VA: 0x15EF834 Slot: 18
	public override void Clear() { }

	// RVA: 0x15EF6B4 Offset: 0x15EF6B4 VA: 0x15EF6B4
	protected List<int> GetTringlesForGroup(int subMeshGroup) { }

	// RVA: 0x15EF90C Offset: 0x15EF90C VA: 0x15EF90C Slot: 23
	public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition) { }

	// RVA: 0x15EFD24 Offset: 0x15EFD24 VA: 0x15EFD24 Slot: 22
	public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition) { }

	// RVA: 0x15F0130 Offset: 0x15F0130 VA: 0x15F0130 Slot: 21
	public override void AddXYRect(Rect rect, int subMeshGroup, float depth) { }

	// RVA: 0x15F0534 Offset: 0x15F0534 VA: 0x15F0534 Slot: 20
	public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom) { }

	// RVA: 0x15F0608 Offset: 0x15F0608 VA: 0x15F0608
	private Color[] GetColors() { }

	// RVA: 0x15F06C8 Offset: 0x15F06C8 VA: 0x15F06C8
	public void ApplyToMesh(Mesh m) { }

	// RVA: 0x15F084C Offset: 0x15F084C VA: 0x15F084C
	public Mesh Generate(Mesh m) { }

	// RVA: 0x15E82E4 Offset: 0x15E82E4 VA: 0x15E82E4
	public Mesh Generate() { }
}

// Namespace: ChartAndGraph
