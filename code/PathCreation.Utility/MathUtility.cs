// namespace: PathCreation.Utility
// kind: class
// source: dump.cs lines 341494-341547

public static class MathUtility // TypeDefIndex: 5735
{
	// Methods

	// RVA: 0x2B56684 Offset: 0x2B56684 VA: 0x2B56684
	private static MathUtility.PosRotScale LockTransformToSpace(Transform t, PathSpace space) { }

	// RVA: 0x2B53234 Offset: 0x2B53234 VA: 0x2B53234
	public static Vector3 TransformPoint(Vector3 p, Transform t, PathSpace space) { }

	// RVA: 0x2B569E0 Offset: 0x2B569E0 VA: 0x2B569E0
	public static Vector3 InverseTransformPoint(Vector3 p, Transform t, PathSpace space) { }

	// RVA: 0x2B56A68 Offset: 0x2B56A68 VA: 0x2B56A68
	public static Vector3 TransformVector(Vector3 p, Transform t, PathSpace space) { }

	// RVA: 0x2B56AF0 Offset: 0x2B56AF0 VA: 0x2B56AF0
	public static Vector3 InverseTransformVector(Vector3 p, Transform t, PathSpace space) { }

	// RVA: 0x2B56B78 Offset: 0x2B56B78 VA: 0x2B56B78
	public static Vector3 TransformDirection(Vector3 p, Transform t, PathSpace space) { }

	// RVA: 0x2B56C00 Offset: 0x2B56C00 VA: 0x2B56C00
	public static Vector3 InverseTransformDirection(Vector3 p, Transform t, PathSpace space) { }

	// RVA: 0x2B56C88 Offset: 0x2B56C88 VA: 0x2B56C88
	public static bool LineSegmentsIntersect(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2) { }

	// RVA: 0x2B56D10 Offset: 0x2B56D10 VA: 0x2B56D10
	public static bool LinesIntersect(Vector2 a1, Vector2 a2, Vector2 a3, Vector2 a4) { }

	// RVA: 0x2B56D38 Offset: 0x2B56D38 VA: 0x2B56D38
	public static Vector2 PointOfLineLineIntersection(Vector2 a1, Vector2 a2, Vector2 a3, Vector2 a4) { }

	// RVA: 0x2B56EBC Offset: 0x2B56EBC VA: 0x2B56EBC
	public static Vector2 ClosestPointOnLineSegment(Vector2 p, Vector2 a, Vector2 b) { }

	// RVA: 0x2B57054 Offset: 0x2B57054 VA: 0x2B57054
	public static Vector3 ClosestPointOnLineSegment(Vector3 p, Vector3 a, Vector3 b) { }

	// RVA: 0x2B57234 Offset: 0x2B57234 VA: 0x2B57234
	public static int SideOfLine(Vector2 a, Vector2 b, Vector2 c) { }

	// RVA: 0x2B572E8 Offset: 0x2B572E8 VA: 0x2B572E8
	public static float MinAngle(Vector3 a, Vector3 b, Vector3 c) { }

	// RVA: 0x2B573F0 Offset: 0x2B573F0 VA: 0x2B573F0
	public static bool PointInTriangle(Vector2 a, Vector2 b, Vector2 c, Vector2 p) { }

	// RVA: 0x2B5749C Offset: 0x2B5749C VA: 0x2B5749C
	public static bool PointsAreClockwise(Vector2[] points) { }
}

// Namespace: 
