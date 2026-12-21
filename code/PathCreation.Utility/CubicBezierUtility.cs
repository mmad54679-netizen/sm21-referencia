// namespace: PathCreation.Utility
// kind: class
// source: dump.cs lines 341449-341493

public static class CubicBezierUtility // TypeDefIndex: 5734
{
	// Methods

	// RVA: 0x2B53754 Offset: 0x2B53754 VA: 0x2B53754
	public static Vector3 EvaluateCurve(Vector3[] points, float t) { }

	// RVA: 0x2B55790 Offset: 0x2B55790 VA: 0x2B55790
	public static Vector3 EvaluateCurve(Vector3 a1, Vector3 c1, Vector3 c2, Vector3 a2, float t) { }

	// RVA: 0x2B55988 Offset: 0x2B55988 VA: 0x2B55988
	public static Vector3 EvaluateCurveDerivative(Vector3[] points, float t) { }

	// RVA: 0x2B55A0C Offset: 0x2B55A0C VA: 0x2B55A0C
	public static Vector3 EvaluateCurveDerivative(Vector3 a1, Vector3 c1, Vector3 c2, Vector3 a2, float t) { }

	// RVA: 0x2B55C4C Offset: 0x2B55C4C VA: 0x2B55C4C
	public static Vector3 EvaluateCurveSecondDerivative(Vector3[] points, float t) { }

	// RVA: 0x2B55CD0 Offset: 0x2B55CD0 VA: 0x2B55CD0
	public static Vector3 EvaluateCurveSecondDerivative(Vector3 a1, Vector3 c1, Vector3 c2, Vector3 a2, float t) { }

	// RVA: 0x2B55ED0 Offset: 0x2B55ED0 VA: 0x2B55ED0
	public static Vector3 Normal(Vector3[] points, float t) { }

	// RVA: 0x2B55F54 Offset: 0x2B55F54 VA: 0x2B55F54
	public static Vector3 Normal(Vector3 a1, Vector3 c1, Vector3 c2, Vector3 a2, float t) { }

	// RVA: 0x2B560E4 Offset: 0x2B560E4 VA: 0x2B560E4
	public static Bounds CalculateSegmentBounds(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3) { }

	// RVA: 0x2B522A4 Offset: 0x2B522A4 VA: 0x2B522A4
	public static Vector3[][] SplitCurve(Vector3[] points, float t) { }

	// RVA: 0x2B56360 Offset: 0x2B56360 VA: 0x2B56360
	public static float EstimateCurveLength(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3) { }

	// RVA: 0x2B5342C Offset: 0x2B5342C VA: 0x2B5342C
	public static List<float> ExtremePointTimes(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3) { }

	// RVA: 0x2B5652C Offset: 0x2B5652C VA: 0x2B5652C
	private static IEnumerable<float> StationaryPointTimes(float a, float b, float c) { }
}

// Namespace: PathCreation.Utility
