// namespace: Obi
// kind: class
// source: dump.cs lines 408121-408147

public class ObiEdgeMeshContainer // TypeDefIndex: 7548
{
	// Fields
	public Dictionary<EdgeCollider2D, ObiEdgeMeshHandle> handles; // 0x10
	public ObiNativeEdgeMeshHeaderList headers; // 0x18
	public ObiNativeBIHNodeList bihNodes; // 0x20
	public ObiNativeEdgeList edges; // 0x28
	public ObiNativeVector2List vertices; // 0x30

	// Methods

	// RVA: 0x1993688 Offset: 0x1993688 VA: 0x1993688
	public void .ctor() { }

	// RVA: 0x1994358 Offset: 0x1994358 VA: 0x1994358
	public ObiEdgeMeshHandle GetOrCreateEdgeMesh(EdgeCollider2D source) { }

	// RVA: 0x19947E0 Offset: 0x19947E0 VA: 0x19947E0
	public void DestroyEdgeMesh(ObiEdgeMeshHandle handle) { }

	// RVA: 0x1993DC8 Offset: 0x1993DC8 VA: 0x1993DC8
	public void Dispose() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2663C Offset: 0xE2663C VA: 0xE2663C
[Serializable]
