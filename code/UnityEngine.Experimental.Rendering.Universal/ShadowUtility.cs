// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346678-346710

internal class ShadowUtility // TypeDefIndex: 5888
{
	// Methods

	// RVA: 0x1BB2F90 Offset: 0x1BB2F90 VA: 0x1BB2F90
	private static ShadowUtility.Edge CreateEdge(int triangleIndexA, int triangleIndexB, List<Vector3> vertices, List<int> triangles) { }

	// RVA: 0x1BB31B0 Offset: 0x1BB31B0 VA: 0x1BB31B0
	private static void PopulateEdgeArray(List<Vector3> vertices, List<int> triangles, List<ShadowUtility.Edge> edges) { }

	// RVA: 0x1BB32F0 Offset: 0x1BB32F0 VA: 0x1BB32F0
	private static bool IsOutsideEdge(int edgeIndex, List<ShadowUtility.Edge> edgesToProcess) { }

	// RVA: 0x1BB347C Offset: 0x1BB347C VA: 0x1BB347C
	private static void SortEdges(List<ShadowUtility.Edge> edgesToProcess) { }

	// RVA: 0x1BB34D4 Offset: 0x1BB34D4 VA: 0x1BB34D4
	private static void CreateShadowTriangles(List<Vector3> vertices, List<int> triangles, List<Vector4> tangents, List<ShadowUtility.Edge> edges) { }

	// RVA: 0x1BB36B8 Offset: 0x1BB36B8 VA: 0x1BB36B8
	private static object InterpCustomVertexData(Vec3 position, object[] data, float[] weights) { }

	// RVA: 0x1BB36E8 Offset: 0x1BB36E8 VA: 0x1BB36E8
	private static void InitializeTangents(int tangentsToAdd, List<Vector4> tangents) { }

	// RVA: 0x1BB2490 Offset: 0x1BB2490 VA: 0x1BB2490
	public static void GenerateShadowMesh(Mesh mesh, Vector3[] shapePath) { }

	// RVA: 0x1BB3798 Offset: 0x1BB3798 VA: 0x1BB3798
	public void .ctor() { }
}

// Namespace: 
