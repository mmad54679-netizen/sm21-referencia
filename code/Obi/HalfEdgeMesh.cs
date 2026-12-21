// namespace: Obi
// kind: class
// source: dump.cs lines 403670-403766

public class HalfEdgeMesh // TypeDefIndex: 7433
{
	// Fields
	public Mesh inputMesh; // 0x10
	public Vector3 scale; // 0x18
	private float _area; // 0x24
	private float _volume; // 0x28
	[SerializeField] // RVA: 0xE26AEC Offset: 0xE26AEC VA: 0xE26AEC
	[HideInInspector] // RVA: 0xE26AEC Offset: 0xE26AEC VA: 0xE26AEC
	public bool containsData; // 0x2C
	[SerializeField] // RVA: 0xE26B24 Offset: 0xE26B24 VA: 0xE26B24
	[HideInInspector] // RVA: 0xE26B24 Offset: 0xE26B24 VA: 0xE26B24
	public List<HalfEdgeMesh.Vertex> vertices; // 0x30
	[SerializeField] // RVA: 0xE26B5C Offset: 0xE26B5C VA: 0xE26B5C
	[HideInInspector] // RVA: 0xE26B5C Offset: 0xE26B5C VA: 0xE26B5C
	public List<HalfEdgeMesh.HalfEdge> halfEdges; // 0x38
	[SerializeField] // RVA: 0xE26B94 Offset: 0xE26B94 VA: 0xE26B94
	[HideInInspector] // RVA: 0xE26B94 Offset: 0xE26B94 VA: 0xE26B94
	public List<HalfEdgeMesh.HalfEdge> borderEdges; // 0x40
	[SerializeField] // RVA: 0xE26BCC Offset: 0xE26BCC VA: 0xE26BCC
	[HideInInspector] // RVA: 0xE26BCC Offset: 0xE26BCC VA: 0xE26BCC
	public List<HalfEdgeMesh.Face> faces; // 0x48
	[SerializeField] // RVA: 0xE26C04 Offset: 0xE26C04 VA: 0xE26C04
	[HideInInspector] // RVA: 0xE26C04 Offset: 0xE26C04 VA: 0xE26C04
	public List<Vector3> restNormals; // 0x50
	[SerializeField] // RVA: 0xE26C3C Offset: 0xE26C3C VA: 0xE26C3C
	[HideInInspector] // RVA: 0xE26C3C Offset: 0xE26C3C VA: 0xE26C3C
	public List<Quaternion> restOrientations; // 0x58
	[SerializeField] // RVA: 0xE26C74 Offset: 0xE26C74 VA: 0xE26C74
	[HideInInspector] // RVA: 0xE26C74 Offset: 0xE26C74 VA: 0xE26C74
	public List<int> rawToWelded; // 0x60

	// Properties
	public bool ContainsData { get; }
	public bool closed { get; }
	public float area { get; }
	public float volume { get; }

	// Methods

	// RVA: 0x1DFBCF4 Offset: 0x1DFBCF4 VA: 0x1DFBCF4
	public bool get_ContainsData() { }

	// RVA: 0x1DFBCFC Offset: 0x1DFBCFC VA: 0x1DFBCFC
	public bool get_closed() { }

	// RVA: 0x1DFBD54 Offset: 0x1DFBD54 VA: 0x1DFBD54
	public float get_area() { }

	// RVA: 0x1DFBD5C Offset: 0x1DFBD5C VA: 0x1DFBD5C
	public float get_volume() { }

	// RVA: 0x1DFBD64 Offset: 0x1DFBD64 VA: 0x1DFBD64
	public void .ctor() { }

	// RVA: 0x1DFBEEC Offset: 0x1DFBEEC VA: 0x1DFBEEC
	public void .ctor(HalfEdgeMesh halfEdge) { }

	// RVA: 0x1DFC1CC Offset: 0x1DFC1CC VA: 0x1DFC1CC
	public void Generate() { }

	// RVA: 0x1DFD00C Offset: 0x1DFD00C VA: 0x1DFD00C
	private void CalculateRestNormals() { }

	// RVA: 0x1DFD4A4 Offset: 0x1DFD4A4 VA: 0x1DFD4A4
	private void CalculateRestOrientations() { }

	// RVA: 0x1DFD6D4 Offset: 0x1DFD6D4 VA: 0x1DFD6D4
	public void SwapVertices(int index1, int index2) { }

	// RVA: 0x1DFDA2C Offset: 0x1DFDA2C VA: 0x1DFDA2C
	public int GetHalfEdgeStartVertex(HalfEdgeMesh.HalfEdge edge) { }

	// RVA: 0x1DFDB00 Offset: 0x1DFDB00 VA: 0x1DFDB00
	public float GetFaceArea(HalfEdgeMesh.Face face) { }

	[IteratorStateMachineAttribute] // RVA: 0xE285C8 Offset: 0xE285C8 VA: 0xE285C8
	// RVA: 0x1DFDD88 Offset: 0x1DFDD88 VA: 0x1DFDD88
	public IEnumerable<HalfEdgeMesh.Vertex> GetNeighbourVerticesEnumerator(HalfEdgeMesh.Vertex vertex) { }

	[IteratorStateMachineAttribute] // RVA: 0xE2862C Offset: 0xE2862C VA: 0xE2862C
	// RVA: 0x1DFDE5C Offset: 0x1DFDE5C VA: 0x1DFDE5C
	public IEnumerable<HalfEdgeMesh.HalfEdge> GetNeighbourEdgesEnumerator(HalfEdgeMesh.Vertex vertex) { }

	[IteratorStateMachineAttribute] // RVA: 0xE28690 Offset: 0xE28690 VA: 0xE28690
	// RVA: 0x1DFDF30 Offset: 0x1DFDF30 VA: 0x1DFDF30
	public IEnumerable<HalfEdgeMesh.Face> GetNeighbourFacesEnumerator(HalfEdgeMesh.Vertex vertex) { }

	// RVA: 0x1DFE004 Offset: 0x1DFE004 VA: 0x1DFE004
	public List<int> GetEdgeList() { }

	// RVA: 0x1DFE188 Offset: 0x1DFE188 VA: 0x1DFE188
	public bool IsSplit(int halfEdgeIndex) { }
}

// Namespace: 
[Serializable]
