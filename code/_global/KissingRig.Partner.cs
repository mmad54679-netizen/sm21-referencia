// namespace: (global)
// kind: class
// source: dump.cs lines 423767-423803

public class KissingRig.Partner // TypeDefIndex: 7866
{
	// Fields
	public FullBodyBipedIK ik; // 0x10
	public Transform mouth; // 0x18
	public Transform mouthTarget; // 0x20
	public Transform touchTargetLeftHand; // 0x28
	public Transform touchTargetRightHand; // 0x30
	public float bodyWeightHorizontal; // 0x38
	public float bodyWeightVertical; // 0x3C
	public float neckRotationWeight; // 0x40
	public float headTiltAngle; // 0x44
	public Vector3 headTiltAxis; // 0x48
	private Quaternion neckRotation; // 0x54

	// Properties
	private Transform neck { get; }

	// Methods

	// RVA: 0x1D2CEFC Offset: 0x1D2CEFC VA: 0x1D2CEFC
	public void Initiate() { }

	// RVA: 0x1D2CF7C Offset: 0x1D2CF7C VA: 0x1D2CF7C
	public void Update(float weight) { }

	// RVA: 0x1D2D7C4 Offset: 0x1D2D7C4 VA: 0x1D2D7C4
	private Transform get_neck() { }

	// RVA: 0x1D2D5E8 Offset: 0x1D2D5E8 VA: 0x1D2D5E8
	private void InverseTransformEffector(FullBodyBipedEffector effector, Transform target, Vector3 targetPosition, float weight) { }

	// RVA: 0x1D2D81C Offset: 0x1D2D81C VA: 0x1D2D81C
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
