// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347191-347223

internal static class MeshUtils // TypeDefIndex: 5903
{
	// Fields
	public const int Undef = -1;

	// Methods

	// RVA: 0x1C21658 Offset: 0x1C21658 VA: 0x1C21658
	public static MeshUtils.Edge MakeEdge(MeshUtils.Edge eNext) { }

	// RVA: 0x1C21A20 Offset: 0x1C21A20 VA: 0x1C21A20
	public static void Splice(MeshUtils.Edge a, MeshUtils.Edge b) { }

	// RVA: 0x1C216EC Offset: 0x1C216EC VA: 0x1C216EC
	public static void MakeVertex(MeshUtils.Edge eOrig, MeshUtils.Vertex vNext) { }

	// RVA: 0x1C21788 Offset: 0x1C21788 VA: 0x1C21788
	public static void MakeFace(MeshUtils.Edge eOrig, MeshUtils.Face fNext) { }

	// RVA: 0x1C21BC8 Offset: 0x1C21BC8 VA: 0x1C21BC8
	public static void KillEdge(MeshUtils.Edge eDel) { }

	// RVA: 0x1C218F0 Offset: 0x1C218F0 VA: 0x1C218F0
	public static void KillVertex(MeshUtils.Vertex vDel, MeshUtils.Vertex newOrg) { }

	// RVA: 0x1C21988 Offset: 0x1C21988 VA: 0x1C21988
	public static void KillFace(MeshUtils.Face fDel, MeshUtils.Face newLFace) { }

	// RVA: 0x1C22264 Offset: 0x1C22264 VA: 0x1C22264
	public static float FaceArea(MeshUtils.Face f) { }
}

// Namespace: 
