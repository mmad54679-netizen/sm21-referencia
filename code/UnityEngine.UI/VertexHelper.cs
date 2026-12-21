// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 303016-303100

public class VertexHelper : IDisposable // TypeDefIndex: 4828
{
	// Fields
	private List<Vector3> m_Positions; // 0x10
	private List<Color32> m_Colors; // 0x18
	private List<Vector2> m_Uv0S; // 0x20
	private List<Vector2> m_Uv1S; // 0x28
	private List<Vector2> m_Uv2S; // 0x30
	private List<Vector2> m_Uv3S; // 0x38
	private List<Vector3> m_Normals; // 0x40
	private List<Vector4> m_Tangents; // 0x48
	private List<int> m_Indices; // 0x50
	private static readonly Vector4 s_DefaultTangent; // 0x0
	private static readonly Vector3 s_DefaultNormal; // 0x10
	private bool m_ListsInitalized; // 0x58

	// Properties
	public int currentVertCount { get; }
	public int currentIndexCount { get; }

	// Methods

	// RVA: 0x2B642F4 Offset: 0x2B642F4 VA: 0x2B642F4
	public void .ctor() { }

	// RVA: 0x2B642FC Offset: 0x2B642FC VA: 0x2B642FC
	public void .ctor(Mesh m) { }

	// RVA: 0x2B644D8 Offset: 0x2B644D8 VA: 0x2B644D8
	private void InitializeListIfRequired() { }

	// RVA: 0x2B64664 Offset: 0x2B64664 VA: 0x2B64664 Slot: 4
	public void Dispose() { }

	// RVA: 0x2B62E70 Offset: 0x2B62E70 VA: 0x2B62E70
	public void Clear() { }

	// RVA: 0x2B64818 Offset: 0x2B64818 VA: 0x2B64818
	public int get_currentVertCount() { }

	// RVA: 0x2B6486C Offset: 0x2B6486C VA: 0x2B6486C
	public int get_currentIndexCount() { }

	// RVA: 0x2B648C0 Offset: 0x2B648C0 VA: 0x2B648C0
	public void PopulateUIVertex(ref UIVertex vertex, int i) { }

	// RVA: 0x2B64AA0 Offset: 0x2B64AA0 VA: 0x2B64AA0
	public void SetUIVertex(UIVertex vertex, int i) { }

	// RVA: 0x2B64BEC Offset: 0x2B64BEC VA: 0x2B64BEC
	public void FillMesh(Mesh mesh) { }

	// RVA: 0x2B64D50 Offset: 0x2B64D50 VA: 0x2B64D50
	public void AddVert(Vector3 position, Color32 color, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3, Vector3 normal, Vector4 tangent) { }

	// RVA: 0x2B64F10 Offset: 0x2B64F10 VA: 0x2B64F10
	public void AddVert(Vector3 position, Color32 color, Vector2 uv0, Vector2 uv1, Vector3 normal, Vector4 tangent) { }

	// RVA: 0x2B6501C Offset: 0x2B6501C VA: 0x2B6501C
	public void AddVert(Vector3 position, Color32 color, Vector2 uv0) { }

	// RVA: 0x2B6514C Offset: 0x2B6514C VA: 0x2B6514C
	public void AddVert(UIVertex v) { }

	// RVA: 0x2B651BC Offset: 0x2B651BC VA: 0x2B651BC
	public void AddTriangle(int idx0, int idx1, int idx2) { }

	// RVA: 0x2B62F88 Offset: 0x2B62F88 VA: 0x2B62F88
	public void AddUIVertexQuad(UIVertex[] verts) { }

	// RVA: 0x2B65264 Offset: 0x2B65264 VA: 0x2B65264
	public void AddUIVertexStream(List<UIVertex> verts, List<int> indices) { }

	// RVA: 0x2B65318 Offset: 0x2B65318 VA: 0x2B65318
	public void AddUIVertexTriangleStream(List<UIVertex> verts) { }

	// RVA: 0x2B6536C Offset: 0x2B6536C VA: 0x2B6536C
	public void GetUIVertexStream(List<UIVertex> stream) { }

	// RVA: 0x2B653C0 Offset: 0x2B653C0 VA: 0x2B653C0
	private static void .cctor() { }
}

// Namespace: UnityEngine.UI
[ObsoleteAttribute] // RVA: 0xDE9950 Offset: 0xDE9950 VA: 0xDE9950
