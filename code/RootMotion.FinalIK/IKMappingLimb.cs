// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427729-427782

public class IKMappingLimb : IKMapping // TypeDefIndex: 7964
{
	// Fields
	public Transform parentBone; // 0x10
	public Transform bone1; // 0x18
	public Transform bone2; // 0x20
	public Transform bone3; // 0x28
	[RangeAttribute] // RVA: 0xE2EAF4 Offset: 0xE2EAF4 VA: 0xE2EAF4
	public float maintainRotationWeight; // 0x30
	[RangeAttribute] // RVA: 0xE2EB0C Offset: 0xE2EB0C VA: 0xE2EB0C
	public float weight; // 0x34
	private IKMapping.BoneMap boneMapParent; // 0x38
	private IKMapping.BoneMap boneMap1; // 0x40
	private IKMapping.BoneMap boneMap2; // 0x48
	private IKMapping.BoneMap boneMap3; // 0x50

	// Methods

	// RVA: 0x26D41C4 Offset: 0x26D41C4 VA: 0x26D41C4 Slot: 4
	public override bool IsValid(IKSolver solver, ref string message) { }

	// RVA: 0x26D4248 Offset: 0x26D4248 VA: 0x26D4248
	public IKMapping.BoneMap GetBoneMap(IKMappingLimb.BoneMapType boneMap) { }

	// RVA: 0x26D431C Offset: 0x26D431C VA: 0x26D431C
	public void SetLimbOrientation(Vector3 upper, Vector3 lower) { }

	// RVA: 0x26D4670 Offset: 0x26D4670 VA: 0x26D4670
	public void .ctor() { }

	// RVA: 0x26D4770 Offset: 0x26D4770 VA: 0x26D4770
	public void .ctor(Transform bone1, Transform bone2, Transform bone3, Transform parentBone) { }

	// RVA: 0x26D489C Offset: 0x26D489C VA: 0x26D489C
	public void SetBones(Transform bone1, Transform bone2, Transform bone3, Transform parentBone) { }

	// RVA: 0x26D48A8 Offset: 0x26D48A8 VA: 0x26D48A8
	public void StoreDefaultLocalState() { }

	// RVA: 0x26D4950 Offset: 0x26D4950 VA: 0x26D4950
	public void FixTransforms() { }

	// RVA: 0x26D4A08 Offset: 0x26D4A08 VA: 0x26D4A08 Slot: 5
	public override void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x26D4C78 Offset: 0x26D4C78 VA: 0x26D4C78
	public void ReadPose() { }

	// RVA: 0x26D4D30 Offset: 0x26D4D30 VA: 0x26D4D30
	public void WritePose(IKSolverFullBody solver, bool fullBody) { }
}

// Namespace: 
[Serializable]
