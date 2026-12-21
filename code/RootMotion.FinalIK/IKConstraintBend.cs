// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427391-427460

public class IKConstraintBend // TypeDefIndex: 7959
{
	// Fields
	public Transform bone1; // 0x10
	public Transform bone2; // 0x18
	public Transform bone3; // 0x20
	public Transform bendGoal; // 0x28
	public Vector3 direction; // 0x30
	public Quaternion rotationOffset; // 0x3C
	[RangeAttribute] // RVA: 0xE2EA5C Offset: 0xE2EA5C VA: 0xE2EA5C
	public float weight; // 0x4C
	public Vector3 defaultLocalDirection; // 0x50
	public Vector3 defaultChildDirection; // 0x5C
	public float clampF; // 0x68
	private int chainIndex1; // 0x6C
	private int nodeIndex1; // 0x70
	private int chainIndex2; // 0x74
	private int nodeIndex2; // 0x78
	private int chainIndex3; // 0x7C
	private int nodeIndex3; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE2EA74 Offset: 0xE2EA74 VA: 0xE2EA74
	private bool <initiated>k__BackingField; // 0x84
	private bool limbOrientationsSet; // 0x85

	// Properties
	public bool initiated { get; set; }

	// Methods

	// RVA: 0x26CF240 Offset: 0x26CF240 VA: 0x26CF240
	public bool IsValid(IKSolverFullBody solver, Warning.Logger logger) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35DF0 Offset: 0xE35DF0 VA: 0xE35DF0
	// RVA: 0x26CF408 Offset: 0x26CF408 VA: 0x26CF408
	public bool get_initiated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E00 Offset: 0xE35E00 VA: 0xE35E00
	// RVA: 0x26CF410 Offset: 0x26CF410 VA: 0x26CF410
	private void set_initiated(bool value) { }

	// RVA: 0x26CF41C Offset: 0x26CF41C VA: 0x26CF41C
	public void .ctor() { }

	// RVA: 0x26CF4A0 Offset: 0x26CF4A0 VA: 0x26CF4A0
	public void .ctor(Transform bone1, Transform bone2, Transform bone3) { }

	// RVA: 0x26CF54C Offset: 0x26CF54C VA: 0x26CF54C
	public void SetBones(Transform bone1, Transform bone2, Transform bone3) { }

	// RVA: 0x26CF558 Offset: 0x26CF558 VA: 0x26CF558
	public void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x26CFAAC Offset: 0x26CFAAC VA: 0x26CFAAC
	public void SetLimbOrientation(Vector3 upper, Vector3 lower, Vector3 last) { }

	// RVA: 0x26CFCE4 Offset: 0x26CFCE4 VA: 0x26CFCE4
	public void LimitBend(float solverWeight, float positionWeight) { }

	// RVA: 0x26D0180 Offset: 0x26D0180 VA: 0x26D0180
	public Vector3 GetDir(IKSolverFullBody solver) { }

	// RVA: 0x26CF87C Offset: 0x26CF87C VA: 0x26CF87C
	private Vector3 OrthoToLimb(IKSolverFullBody solver, Vector3 tangent) { }

	// RVA: 0x26CF994 Offset: 0x26CF994 VA: 0x26CF994
	private Vector3 OrthoToBone1(IKSolverFullBody solver, Vector3 tangent) { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
