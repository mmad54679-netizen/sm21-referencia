// namespace: Obi
// kind: class
// source: dump.cs lines 408330-408356

public class ObiTriangleMeshContainer // TypeDefIndex: 7559
{
	// Fields
	public Dictionary<Mesh, ObiTriangleMeshHandle> handles; // 0x10
	public ObiNativeTriangleMeshHeaderList headers; // 0x18
	public ObiNativeBIHNodeList bihNodes; // 0x20
	public ObiNativeTriangleList triangles; // 0x28
	public ObiNativeVector3List vertices; // 0x30

	// Methods

	// RVA: 0x2321420 Offset: 0x2321420 VA: 0x2321420
	public void .ctor() { }

	// RVA: 0x2321534 Offset: 0x2321534 VA: 0x2321534
	public ObiTriangleMeshHandle GetOrCreateTriangleMesh(Mesh source) { }

	// RVA: 0x2321AFC Offset: 0x2321AFC VA: 0x2321AFC
	public void DestroyTriangleMesh(ObiTriangleMeshHandle handle) { }

	// RVA: 0x2321DC8 Offset: 0x2321DC8 VA: 0x2321DC8
	public void Dispose() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2664C Offset: 0xE2664C VA: 0xE2664C
[Serializable]
