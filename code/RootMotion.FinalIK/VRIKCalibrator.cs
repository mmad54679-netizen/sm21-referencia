// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432998-433019

public static class VRIKCalibrator // TypeDefIndex: 8076
{
	// Methods

	// RVA: 0x1F3D0F8 Offset: 0x1F3D0F8 VA: 0x1F3D0F8
	public static void RecalibrateScale(VRIK ik, VRIKCalibrator.Settings settings) { }

	// RVA: 0x1F3D260 Offset: 0x1F3D260 VA: 0x1F3D260
	public static VRIKCalibrator.CalibrationData Calibrate(VRIK ik, VRIKCalibrator.Settings settings, Transform headTracker, Transform bodyTracker, Transform leftHandTracker, Transform rightHandTracker, Transform leftFootTracker, Transform rightFootTracker) { }

	// RVA: 0x1F3E58C Offset: 0x1F3E58C VA: 0x1F3E58C
	private static void CalibrateLeg(VRIKCalibrator.Settings settings, Transform tracker, IKSolverVR.Leg leg, Transform lastBone, Vector3 rootForward, bool isLeft) { }

	// RVA: 0x1F3ED4C Offset: 0x1F3ED4C VA: 0x1F3ED4C
	public static void Calibrate(VRIK ik, VRIKCalibrator.CalibrationData data, Transform headTracker, Transform bodyTracker, Transform leftHandTracker, Transform rightHandTracker, Transform leftFootTracker, Transform rightFootTracker) { }

	// RVA: 0x1F3F7F0 Offset: 0x1F3F7F0 VA: 0x1F3F7F0
	private static void CalibrateLeg(VRIKCalibrator.CalibrationData data, Transform tracker, IKSolverVR.Leg leg, Transform lastBone, Vector3 rootForward, bool isLeft) { }
}

// Namespace: 
[Serializable]
