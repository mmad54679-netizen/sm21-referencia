// namespace: TMPro
// kind: struct
// source: dump.cs lines 393311-393370

public struct TMP_MeshInfo // TypeDefIndex: 7118
{
	// Fields
	private static readonly Color32 s_DefaultColor; // 0x0
	private static readonly Vector3 s_DefaultNormal; // 0x4
	private static readonly Vector4 s_DefaultTangent; // 0x10
	private static readonly Bounds s_DefaultBounds; // 0x20
	public Mesh mesh; // 0x0
	public int vertexCount; // 0x8
	public Vector3[] vertices; // 0x10
	public Vector3[] normals; // 0x18
	public Vector4[] tangents; // 0x20
	public Vector2[] uvs0; // 0x28
	public Vector2[] uvs2; // 0x30
	public Color32[] colors32; // 0x38
	public int[] triangles; // 0x40

	// Methods

	// RVA: 0xF30D0C Offset: 0xF30D0C VA: 0xF30D0C
	public void .ctor(Mesh mesh, int size) { }

	// RVA: 0xF30D14 Offset: 0xF30D14 VA: 0xF30D14
	public void .ctor(Mesh mesh, int size, bool isVolumetric) { }

	// RVA: 0xF30D20 Offset: 0xF30D20 VA: 0xF30D20
	public void ResizeMeshInfo(int size) { }

	// RVA: 0xF30D28 Offset: 0xF30D28 VA: 0xF30D28
	public void ResizeMeshInfo(int size, bool isVolumetric) { }

	// RVA: 0xF30D34 Offset: 0xF30D34 VA: 0xF30D34
	public void Clear() { }

	// RVA: 0xF30D3C Offset: 0xF30D3C VA: 0xF30D3C
	public void Clear(bool uploadChanges) { }

	// RVA: 0xF30D48 Offset: 0xF30D48 VA: 0xF30D48
	public void ClearUnusedVertices() { }

	// RVA: 0xF30D50 Offset: 0xF30D50 VA: 0xF30D50
	public void ClearUnusedVertices(int startIndex) { }

	// RVA: 0xF30D58 Offset: 0xF30D58 VA: 0xF30D58
	public void ClearUnusedVertices(int startIndex, bool updateMesh) { }

	// RVA: 0xF30D64 Offset: 0xF30D64 VA: 0xF30D64
	public void SortGeometry(VertexSortingOrder order) { }

	// RVA: 0xF30D6C Offset: 0xF30D6C VA: 0xF30D6C
	public void SortGeometry(IList<int> sortingOrder) { }

	// RVA: 0xF30D74 Offset: 0xF30D74 VA: 0xF30D74
	public void SwapVertexData(int src, int dst) { }

	// RVA: 0x151257C Offset: 0x151257C VA: 0x151257C
	private static void .cctor() { }
}

// Namespace: TMPro
