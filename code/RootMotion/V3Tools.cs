// namespace: RootMotion
// kind: class
// source: dump.cs lines 422784-422813

public static class V3Tools // TypeDefIndex: 7831
{
	// Methods

	// RVA: 0x2AE94DC Offset: 0x2AE94DC VA: 0x2AE94DC
	public static Vector3 Lerp(Vector3 fromVector, Vector3 toVector, float weight) { }

	// RVA: 0x2AE95D4 Offset: 0x2AE95D4 VA: 0x2AE95D4
	public static Vector3 Slerp(Vector3 fromVector, Vector3 toVector, float weight) { }

	// RVA: 0x2AE96CC Offset: 0x2AE96CC VA: 0x2AE96CC
	public static Vector3 ExtractVertical(Vector3 v, Vector3 verticalAxis, float weight) { }

	// RVA: 0x2AE97C4 Offset: 0x2AE97C4 VA: 0x2AE97C4
	public static Vector3 ExtractHorizontal(Vector3 v, Vector3 normal, float weight) { }

	// RVA: 0x2AE98C4 Offset: 0x2AE98C4 VA: 0x2AE98C4
	public static Vector3 ClampDirection(Vector3 direction, Vector3 normalDirection, float clampWeight, int clampSmoothing, out bool changed) { }

	// RVA: 0x2AE9B00 Offset: 0x2AE9B00 VA: 0x2AE9B00
	public static Vector3 ClampDirection(Vector3 direction, Vector3 normalDirection, float clampWeight, int clampSmoothing, out float clampValue) { }

	// RVA: 0x2AE9D50 Offset: 0x2AE9D50 VA: 0x2AE9D50
	public static Vector3 LineToPlane(Vector3 origin, Vector3 direction, Vector3 planeNormal, Vector3 planePoint) { }

	// RVA: 0x2AE9F50 Offset: 0x2AE9F50 VA: 0x2AE9F50
	public static Vector3 PointToPlane(Vector3 point, Vector3 planePosition, Vector3 planeNormal) { }
}

// Namespace: RootMotion
