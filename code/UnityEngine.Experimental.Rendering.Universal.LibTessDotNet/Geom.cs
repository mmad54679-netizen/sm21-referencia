// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347045-347098

internal static class Geom // TypeDefIndex: 5900
{
	// Methods

	// RVA: 0x1C20AB4 Offset: 0x1C20AB4 VA: 0x1C20AB4
	public static bool IsWindingInside(WindingRule rule, int n) { }

	// RVA: 0x1C20B90 Offset: 0x1C20B90 VA: 0x1C20B90
	public static bool VertCCW(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w) { }

	// RVA: 0x1C20BE4 Offset: 0x1C20BE4 VA: 0x1C20BE4
	public static bool VertEq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs) { }

	// RVA: 0x1C20C28 Offset: 0x1C20C28 VA: 0x1C20C28
	public static bool VertLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs) { }

	// RVA: 0x1C20C78 Offset: 0x1C20C78 VA: 0x1C20C78
	public static float EdgeEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w) { }

	// RVA: 0x1C20CEC Offset: 0x1C20CEC VA: 0x1C20CEC
	public static float EdgeSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w) { }

	// RVA: 0x1C20D50 Offset: 0x1C20D50 VA: 0x1C20D50
	public static bool TransLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs) { }

	// RVA: 0x1C20DA0 Offset: 0x1C20DA0 VA: 0x1C20DA0
	public static float TransEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w) { }

	// RVA: 0x1C20E14 Offset: 0x1C20E14 VA: 0x1C20E14
	public static float TransSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w) { }

	// RVA: 0x1C20E78 Offset: 0x1C20E78 VA: 0x1C20E78
	public static bool EdgeGoesLeft(MeshUtils.Edge e) { }

	// RVA: 0x1C20EC0 Offset: 0x1C20EC0 VA: 0x1C20EC0
	public static bool EdgeGoesRight(MeshUtils.Edge e) { }

	// RVA: 0x1C20EE8 Offset: 0x1C20EE8 VA: 0x1C20EE8
	public static float VertL1dist(MeshUtils.Vertex u, MeshUtils.Vertex v) { }

	// RVA: 0x1C20F84 Offset: 0x1C20F84 VA: 0x1C20F84
	public static void AddWinding(MeshUtils.Edge eDst, MeshUtils.Edge eSrc) { }

	// RVA: 0x1C20FD0 Offset: 0x1C20FD0 VA: 0x1C20FD0
	public static float Interpolate(float a, float x, float b, float y) { }

	// RVA: 0x1C2102C Offset: 0x1C2102C VA: 0x1C2102C
	private static void Swap(ref MeshUtils.Vertex a, ref MeshUtils.Vertex b) { }

	// RVA: 0x1C21040 Offset: 0x1C21040 VA: 0x1C21040
	public static void EdgeIntersect(MeshUtils.Vertex o1, MeshUtils.Vertex d1, MeshUtils.Vertex o2, MeshUtils.Vertex d2, MeshUtils.Vertex v) { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
