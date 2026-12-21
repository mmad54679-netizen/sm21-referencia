// namespace: RootMotion
// kind: class
// source: dump.cs lines 422616-422654

public static class QuaTools // TypeDefIndex: 7827
{
	// Methods

	// RVA: 0x2AE7CB4 Offset: 0x2AE7CB4 VA: 0x2AE7CB4
	public static Quaternion Lerp(Quaternion fromRotation, Quaternion toRotation, float weight) { }

	// RVA: 0x2AE7E00 Offset: 0x2AE7E00 VA: 0x2AE7E00
	public static Quaternion Slerp(Quaternion fromRotation, Quaternion toRotation, float weight) { }

	// RVA: 0x2AE7F4C Offset: 0x2AE7F4C VA: 0x2AE7F4C
	public static Quaternion LinearBlend(Quaternion q, float weight) { }

	// RVA: 0x2AE8060 Offset: 0x2AE8060 VA: 0x2AE8060
	public static Quaternion SphericalBlend(Quaternion q, float weight) { }

	// RVA: 0x2AE8174 Offset: 0x2AE8174 VA: 0x2AE8174
	public static Quaternion FromToAroundAxis(Vector3 fromDirection, Vector3 toDirection, Vector3 axis) { }

	// RVA: 0x2AE8300 Offset: 0x2AE8300 VA: 0x2AE8300
	public static Quaternion RotationToLocalSpace(Quaternion space, Quaternion rotation) { }

	// RVA: 0x2AE83D0 Offset: 0x2AE83D0 VA: 0x2AE83D0
	public static Quaternion FromToRotation(Quaternion from, Quaternion to) { }

	// RVA: 0x2AE8524 Offset: 0x2AE8524 VA: 0x2AE8524
	public static Vector3 GetAxis(Vector3 v) { }

	// RVA: 0x2AE87A8 Offset: 0x2AE87A8 VA: 0x2AE87A8
	public static Quaternion ClampRotation(Quaternion rotation, float clampWeight, int clampSmoothing) { }

	// RVA: 0x2AE89BC Offset: 0x2AE89BC VA: 0x2AE89BC
	public static float ClampAngle(float angle, float clampWeight, int clampSmoothing) { }

	// RVA: 0x2AE8B3C Offset: 0x2AE8B3C VA: 0x2AE8B3C
	public static Quaternion MatchRotation(Quaternion targetRotation, Vector3 targetforwardAxis, Vector3 targetUpAxis, Vector3 forwardAxis, Vector3 upAxis) { }
}

// Namespace: RootMotion
