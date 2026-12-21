// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427795-427858

public class IKMappingSpine : IKMapping // TypeDefIndex: 7966
{
	// Fields
	public Transform[] spineBones; // 0x10
	public Transform leftUpperArmBone; // 0x18
	public Transform rightUpperArmBone; // 0x20
	public Transform leftThighBone; // 0x28
	public Transform rightThighBone; // 0x30
	[RangeAttribute] // RVA: 0xE2EB24 Offset: 0xE2EB24 VA: 0xE2EB24
	public int iterations; // 0x38
	[RangeAttribute] // RVA: 0xE2EB3C Offset: 0xE2EB3C VA: 0xE2EB3C
	public float twistWeight; // 0x3C
	private int rootNodeIndex; // 0x40
	private IKMapping.BoneMap[] spine; // 0x48
	private IKMapping.BoneMap leftUpperArm; // 0x50
	private IKMapping.BoneMap rightUpperArm; // 0x58
	private IKMapping.BoneMap leftThigh; // 0x60
	private IKMapping.BoneMap rightThigh; // 0x68
	private bool useFABRIK; // 0x70

	// Methods

	// RVA: 0x26D4E98 Offset: 0x26D4E98 VA: 0x26D4E98 Slot: 4
	public override bool IsValid(IKSolver solver, ref string message) { }

	// RVA: 0x26D5188 Offset: 0x26D5188 VA: 0x26D5188
	public void .ctor() { }

	// RVA: 0x26D52A4 Offset: 0x26D52A4 VA: 0x26D52A4
	public void .ctor(Transform[] spineBones, Transform leftUpperArmBone, Transform rightUpperArmBone, Transform leftThighBone, Transform rightThighBone) { }

	// RVA: 0x26D53FC Offset: 0x26D53FC VA: 0x26D53FC
	public void SetBones(Transform[] spineBones, Transform leftUpperArmBone, Transform rightUpperArmBone, Transform leftThighBone, Transform rightThighBone) { }

	// RVA: 0x26D540C Offset: 0x26D540C VA: 0x26D540C
	public void StoreDefaultLocalState() { }

	// RVA: 0x26D5474 Offset: 0x26D5474 VA: 0x26D5474
	public void FixTransforms() { }

	// RVA: 0x26D54F4 Offset: 0x26D54F4 VA: 0x26D54F4 Slot: 5
	public override void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x26D5B48 Offset: 0x26D5B48 VA: 0x26D5B48
	private bool UseFABRIK() { }

	// RVA: 0x26D5B80 Offset: 0x26D5B80 VA: 0x26D5B80
	public void ReadPose() { }

	// RVA: 0x26D5E60 Offset: 0x26D5E60 VA: 0x26D5E60
	public void WritePose(IKSolverFullBody solver) { }

	// RVA: 0x26D620C Offset: 0x26D620C VA: 0x26D620C
	public void ForwardReach(Vector3 position) { }

	// RVA: 0x26D62F8 Offset: 0x26D62F8 VA: 0x26D62F8
	private void BackwardReach(Vector3 position) { }

	// RVA: 0x26D63C0 Offset: 0x26D63C0 VA: 0x26D63C0
	private void MapToSolverPositions(IKSolverFullBody solver) { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
