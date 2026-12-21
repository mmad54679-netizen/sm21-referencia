// namespace: (global)
// kind: class
// source: dump.cs lines 430049-430102

public class IKSolverVR.VirtualBone // TypeDefIndex: 8001
{
	// Fields
	public Vector3 readPosition; // 0x10
	public Quaternion readRotation; // 0x1C
	public Vector3 solverPosition; // 0x2C
	public Quaternion solverRotation; // 0x38
	public float length; // 0x48
	public float sqrMag; // 0x4C
	public Vector3 axis; // 0x50

	// Methods

	// RVA: 0x270D5C0 Offset: 0x270D5C0 VA: 0x270D5C0
	public void .ctor(Vector3 position, Quaternion rotation) { }

	// RVA: 0x270D63C Offset: 0x270D63C VA: 0x270D63C
	public void Read(Vector3 position, Quaternion rotation) { }

	// RVA: 0x271A6FC Offset: 0x271A6FC VA: 0x271A6FC
	public static void SwingRotation(IKSolverVR.VirtualBone[] bones, int index, Vector3 swingTarget, float weight = 1) { }

	// RVA: 0x27141D8 Offset: 0x27141D8 VA: 0x27141D8
	public static float PreSolve(ref IKSolverVR.VirtualBone[] bones) { }

	// RVA: 0x27146D8 Offset: 0x27146D8 VA: 0x27146D8
	public static void RotateAroundPoint(IKSolverVR.VirtualBone[] bones, int index, Vector3 point, Quaternion rotation) { }

	// RVA: 0x271A98C Offset: 0x271A98C VA: 0x271A98C
	public static void RotateBy(IKSolverVR.VirtualBone[] bones, int index, Quaternion rotation) { }

	// RVA: 0x2712E30 Offset: 0x2712E30 VA: 0x2712E30
	public static void RotateBy(IKSolverVR.VirtualBone[] bones, Quaternion rotation) { }

	// RVA: 0x271ABC4 Offset: 0x271ABC4 VA: 0x271ABC4
	public static void RotateTo(IKSolverVR.VirtualBone[] bones, int index, Quaternion rotation) { }

	// RVA: 0x271361C Offset: 0x271361C VA: 0x271361C
	public static void SolveTrigonometric(IKSolverVR.VirtualBone[] bones, int first, int second, int third, Vector3 targetPosition, Vector3 bendNormal, float weight) { }

	// RVA: 0x271AC7C Offset: 0x271AC7C VA: 0x271AC7C
	private static Vector3 GetDirectionToBendPoint(Vector3 direction, float directionMag, Vector3 bendDirection, float sqrMag1, float sqrMag2) { }

	// RVA: 0x2719CB8 Offset: 0x2719CB8 VA: 0x2719CB8
	public static void SolveFABRIK(IKSolverVR.VirtualBone[] bones, Vector3 startPosition, Vector3 targetPosition, float weight, float minNormalizedTargetDistance, int iterations, float length, Vector3 startOffset) { }

	// RVA: 0x271AE94 Offset: 0x271AE94 VA: 0x271AE94
	private static Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length) { }

	// RVA: 0x271AF9C Offset: 0x271AF9C VA: 0x271AF9C
	public static void SolveCCD(IKSolverVR.VirtualBone[] bones, Vector3 targetPosition, float weight, int iterations) { }
}

// Namespace: RootMotion.FinalIK
