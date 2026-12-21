// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347099-347148

internal class Mesh : MeshUtils.Pooled<Mesh> // TypeDefIndex: 5901
{
	// Fields
	internal MeshUtils.Vertex _vHead; // 0x10
	internal MeshUtils.Face _fHead; // 0x18
	internal MeshUtils.Edge _eHead; // 0x20
	internal MeshUtils.Edge _eHeadSym; // 0x28

	// Methods

	// RVA: 0x1C213A0 Offset: 0x1C213A0 VA: 0x1C213A0
	public void .ctor() { }

	// RVA: 0x1C214F8 Offset: 0x1C214F8 VA: 0x1C214F8 Slot: 4
	public override void Reset() { }

	// RVA: 0x1C21504 Offset: 0x1C21504 VA: 0x1C21504 Slot: 5
	public override void OnFree() { }

	// RVA: 0x1C21604 Offset: 0x1C21604 VA: 0x1C21604
	public MeshUtils.Edge MakeEdge() { }

	// RVA: 0x1C21830 Offset: 0x1C21830 VA: 0x1C21830
	public void Splice(MeshUtils.Edge eOrg, MeshUtils.Edge eDst) { }

	// RVA: 0x1C21A6C Offset: 0x1C21A6C VA: 0x1C21A6C
	public void Delete(MeshUtils.Edge eDel) { }

	// RVA: 0x1C21C64 Offset: 0x1C21C64 VA: 0x1C21C64
	public MeshUtils.Edge AddEdgeVertex(MeshUtils.Edge eOrg) { }

	// RVA: 0x1C21CD8 Offset: 0x1C21CD8 VA: 0x1C21CD8
	public MeshUtils.Edge SplitEdge(MeshUtils.Edge eOrg) { }

	// RVA: 0x1C21DCC Offset: 0x1C21DCC VA: 0x1C21DCC
	public MeshUtils.Edge Connect(MeshUtils.Edge eOrg, MeshUtils.Edge eDst) { }

	// RVA: 0x1C21E9C Offset: 0x1C21E9C VA: 0x1C21E9C
	public void ZapFace(MeshUtils.Face fZap) { }

	// RVA: 0x1C21FC8 Offset: 0x1C21FC8 VA: 0x1C21FC8
	public void MergeConvexFaces(int maxVertsPerFace) { }

	[ConditionalAttribute] // RVA: 0xE01EA0 Offset: 0xE01EA0 VA: 0xE01EA0
	// RVA: 0x1C22198 Offset: 0x1C22198 VA: 0x1C22198
	public void Check() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
[DefaultMemberAttribute] // RVA: 0xDFF1DC Offset: 0xDFF1DC VA: 0xDFF1DC
