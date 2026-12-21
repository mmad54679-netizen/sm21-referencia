// namespace: Obi
// kind: class
// source: dump.cs lines 404408-404451

public class ObiTearableClothRenderer : ObiClothRendererMeshFilter // TypeDefIndex: 7452
{
	// Fields
	private List<int> clothTriangles; // 0xA8
	private List<Color> clothColors; // 0xB0
	private List<Vector2> clothUV1; // 0xB8
	private List<Vector2> clothUV2; // 0xC0
	private List<Vector2> clothUV3; // 0xC8
	private List<Vector2> clothUV4; // 0xD0

	// Properties
	public override HalfEdgeMesh topology { get; }

	// Methods

	// RVA: 0x231EE78 Offset: 0x231EE78 VA: 0x231EE78 Slot: 4
	public override HalfEdgeMesh get_topology() { }

	// RVA: 0x231EF40 Offset: 0x231EF40 VA: 0x231EF40 Slot: 8
	protected override void OnEnable() { }

	// RVA: 0x231F00C Offset: 0x231F00C VA: 0x231F00C Slot: 9
	protected override void OnDisable() { }

	// RVA: 0x231F0D8 Offset: 0x231F0D8 VA: 0x231F0D8 Slot: 10
	protected override void GetClothMeshData() { }

	// RVA: 0x231F1F4 Offset: 0x231F1F4 VA: 0x231F1F4 Slot: 11
	protected override void SetClothMeshData() { }

	// RVA: 0x231F310 Offset: 0x231F310 VA: 0x231F310
	public void UpdateMesh(object sender, ObiTearableCloth.ObiClothTornEventArgs args) { }

	// RVA: 0x231F360 Offset: 0x231F360 VA: 0x231F360
	private HashSet<int> GetTornMeshVertices(int vertexIndex, List<HalfEdgeMesh.Face> updatedFaces) { }

	// RVA: 0x231F6F4 Offset: 0x231F6F4 VA: 0x231F6F4
	private void UpdateTornMeshVertices(HashSet<int> meshVertices, List<HalfEdgeMesh.Face> updatedFaces) { }

	// RVA: 0x231FE78 Offset: 0x231FE78 VA: 0x231FE78
	public void .ctor() { }
}

// Namespace: Obi
